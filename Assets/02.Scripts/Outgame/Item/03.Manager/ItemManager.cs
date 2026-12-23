using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Outgame.Item
{
    // 기획서 19-2절: 선물 상자가 열리면 보유하지 않은 아이템을 균등 확률로 뽑는다(도감에 없는 것 우선).
    // 뽑은 보상은 획득 카드에서 고를 때까지 대기열에 둔다. 저장하지 않아서 고르기 전에 나가면 다음 접속에 상자가 다시 포장된다.
    public sealed class ItemManager : IDisposable
    {
        private readonly GameState _state;
        private readonly ItemTable _table;
        private readonly IItemModifierSource _itemModifierSource;
        private readonly IGiftBoxEvents _giftBoxes;
        private readonly IRandomSource _randomSource;
        private readonly Dictionary<string, ItemRow> _itemById = new Dictionary<string, ItemRow>();
        private readonly Queue<ItemReward> _pendingRewards = new Queue<ItemReward>();

        public ItemManager(GameState state, ItemTable table, IItemModifierSource itemModifierSource, IGiftBoxEvents giftBoxes, IRandomSource randomSource)
        {
            _state = state;
            _table = table;
            _itemModifierSource = itemModifierSource;
            _giftBoxes = giftBoxes;
            _randomSource = randomSource;
            foreach (ItemRow item in table.Items)
            {
                _itemById[item.Id] = item;
            }

            _giftBoxes.OnGiftOpened += QueueReward;
            _state.OnItemsChanged += NotifyInventoryChanged;
        }

        public event Action OnRewardChanged;

        public event Action OnInventoryChanged;

        public ItemReward CurrentReward
        {
            get { return _pendingRewards.Count > 0 ? _pendingRewards.Peek() : null; }
        }

        public int InventorySize
        {
            get { return _table.InventorySize; }
        }

        public bool IsInventoryFull
        {
            get { return _state.ItemIds.Count >= _table.InventorySize; }
        }

        public IReadOnlyList<ItemRow> AllItems
        {
            get { return _table.Items; }
        }

        public List<ItemRow> ListOwnedItems()
        {
            var ownedItems = new List<ItemRow>(_state.ItemIds.Count);
            foreach (string itemId in _state.ItemIds)
            {
                ownedItems.Add(FindItem(itemId));
            }

            return ownedItems;
        }

        public bool IsCodexComplete
        {
            get { return CountDiscoveredItems() >= _table.Items.Length; }
        }

        public int CountDiscoveredItems()
        {
            return _state.DiscoveredItemIds.Count;
        }

        public bool IsDiscovered(string itemId)
        {
            return Contains(_state.DiscoveredItemIds, itemId);
        }

        public bool IsOwned(string itemId)
        {
            return Contains(_state.ItemIds, itemId);
        }

        public bool CanClaim(ItemClaim claim)
        {
            ItemReward reward = CurrentReward;
            if (reward == null)
            {
                return false;
            }

            if (claim.IsDiscard)
            {
                return true;
            }

            bool isChoiceValid = claim.ChoiceIndex >= 0 && claim.ChoiceIndex < reward.Choices.Count;
            bool isSlotValid = IsInventoryFull
                ? claim.ReplacedSlot >= 0 && claim.ReplacedSlot < _state.ItemIds.Count
                : claim.ReplacedSlot == ItemClaim.NoSlot;
            return isChoiceValid && isSlotValid;
        }

        // 기획서 19-5절: 도감 16/16이면 가지지 않은 아이템을 골라 빈 칸에 넣거나(가득 찼으면) 바꿀 칸을 고른다.
        // 대기 중인 획득 카드에 나온 아이템은 겹치지 않게 뺀다.
        public bool CanEquipFromCodex(string itemId, int replacedSlot)
        {
            if (!IsCodexComplete || !_itemById.TryGetValue(itemId, out ItemRow item) || IsOwned(itemId) || IsPending(item))
            {
                return false;
            }

            return IsInventoryFull
                ? replacedSlot >= 0 && replacedSlot < _state.ItemIds.Count
                : replacedSlot == ItemClaim.NoSlot;
        }

        public void EquipFromCodex(string itemId, int replacedSlot)
        {
            if (!CanEquipFromCodex(itemId, replacedSlot))
            {
                throw new InvalidOperationException($"도감에서 끼울 수 없는 아이템: {itemId}, 슬롯 {replacedSlot}");
            }

            _state.EquipItem(itemId, replacedSlot);
        }

        public void Claim(ItemClaim claim)
        {
            if (!CanClaim(claim))
            {
                throw new InvalidOperationException($"받을 수 없는 아이템 선택: {claim.ChoiceIndex}, 슬롯 {claim.ReplacedSlot}");
            }

            ItemReward reward = _pendingRewards.Dequeue();
            var shownItemIds = new List<string>(reward.Choices.Count);
            foreach (ItemRow choice in reward.Choices)
            {
                shownItemIds.Add(choice.Id);
            }

            string keptItemId = claim.IsDiscard ? null : reward.Choices[claim.ChoiceIndex].Id;
            _state.ClaimGift(shownItemIds, keptItemId, claim.ReplacedSlot);
            OnRewardChanged?.Invoke();
        }

        public void Dispose()
        {
            _giftBoxes.OnGiftOpened -= QueueReward;
            _state.OnItemsChanged -= NotifyInventoryChanged;
        }

        private void QueueReward(int dieIndex)
        {
            int choiceCount = _itemModifierSource.CalculateModifiers().GiftChoiceCount;
            List<ItemRow> choices = DrawChoices(choiceCount);
            if (choices.Count == 0)
            {
                return;
            }

            var isNewByChoice = new List<bool>(choices.Count);
            foreach (ItemRow choice in choices)
            {
                isNewByChoice.Add(!IsDiscovered(choice.Id));
            }

            _pendingRewards.Enqueue(new ItemReward(choices, isNewByChoice));
            OnRewardChanged?.Invoke();
        }

        private List<ItemRow> DrawChoices(int choiceCount)
        {
            List<ItemRow> candidates = ListDrawableItems(onlyUndiscovered: true);
            if (candidates.Count < choiceCount)
            {
                List<ItemRow> discovered = ListDrawableItems(onlyUndiscovered: false);
                discovered.RemoveAll(item => candidates.Contains(item));
                Shuffle(discovered);
                Shuffle(candidates);
                candidates.AddRange(discovered);
                return candidates.GetRange(0, Math.Min(choiceCount, candidates.Count));
            }

            Shuffle(candidates);
            return candidates.GetRange(0, choiceCount);
        }

        // 지금 가진 아이템과 대기 중인 다른 보상에 이미 나온 아이템은 뺀다.
        private List<ItemRow> ListDrawableItems(bool onlyUndiscovered)
        {
            var candidates = new List<ItemRow>(_table.Items.Length);
            foreach (ItemRow item in _table.Items)
            {
                bool isExcluded = IsOwned(item.Id) || IsPending(item) || (onlyUndiscovered && IsDiscovered(item.Id));
                if (!isExcluded)
                {
                    candidates.Add(item);
                }
            }

            return candidates;
        }

        private bool IsPending(ItemRow item)
        {
            foreach (ItemReward reward in _pendingRewards)
            {
                foreach (ItemRow choice in reward.Choices)
                {
                    if (choice == item)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void Shuffle(List<ItemRow> items)
        {
            for (int slot = items.Count - 1; slot > 0; slot--)
            {
                int swapIndex = Math.Min(slot, (int)(_randomSource.NextDouble() * (slot + 1)));
                (items[slot], items[swapIndex]) = (items[swapIndex], items[slot]);
            }
        }

        private ItemRow FindItem(string itemId)
        {
            if (!_itemById.TryGetValue(itemId, out ItemRow item))
            {
                throw new InvalidOperationException($"ItemTable에 없는 보유 아이템: {itemId}");
            }

            return item;
        }

        private static bool Contains(IReadOnlyList<string> ids, string itemId)
        {
            foreach (string id in ids)
            {
                if (id == itemId)
                {
                    return true;
                }
            }

            return false;
        }

        private void NotifyInventoryChanged()
        {
            OnInventoryChanged?.Invoke();
        }
    }
}
