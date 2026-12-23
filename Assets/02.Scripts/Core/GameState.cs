using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    public sealed class GameState
    {
        private readonly Dictionary<string, int> _diceCountsById;
        private readonly Dictionary<string, int> _upgradeLevelsById;
        private readonly List<string> _augmentIds;
        private readonly List<string> _itemIds;
        private readonly List<string> _discoveredItemIds;

        private GameState(
            double gold,
            double totalEarnedGold,
            double bestRollGold,
            int rollCount,
            double playTimeSeconds,
            bool isCleared,
            Dictionary<string, int> diceCountsById,
            Dictionary<string, int> upgradeLevelsById,
            List<string> augmentIds,
            ItemOwnership items)
        {
            _itemIds = items.ItemIds;
            _discoveredItemIds = items.DiscoveredItemIds;
            ClaimedGiftCount = items.ClaimedGiftCount;
            Gold = gold;
            TotalEarnedGold = totalEarnedGold;
            BestRollGold = bestRollGold;
            RollCount = rollCount;
            PlayTimeSeconds = playTimeSeconds;
            IsCleared = isCleared;
            _diceCountsById = diceCountsById;
            _upgradeLevelsById = upgradeLevelsById;
            _augmentIds = augmentIds;
        }

        public double Gold { get; private set; }

        public double TotalEarnedGold { get; private set; }

        public double BestRollGold { get; private set; }

        public int RollCount { get; private set; }

        public double PlayTimeSeconds { get; private set; }

        public bool IsCleared { get; private set; }

        public int ClaimedGiftCount { get; private set; }

        public event Action<double> OnGoldChanged;

        // 보유 아이템(인벤토리)이나 도감이 바뀌었을 때.
        public event Action OnItemsChanged;

        public event Action<int> OnDiceCountChanged;

        public event Action<string, int> OnUpgradeLevelChanged;

        public event Action<string> OnAugmentAdded;

        // 저장할 변경이 생겼다는 신호. 값별 이벤트(OnGoldChanged 등)를 낸 뒤 마지막에 한 번 낸다.
        public event Action OnStateChanged;

        public IReadOnlyList<string> AugmentIds
        {
            get { return _augmentIds; }
        }

        public IReadOnlyDictionary<string, int> DiceCountsById
        {
            get { return _diceCountsById; }
        }

        // 인벤토리 슬롯 순서.
        public IReadOnlyList<string> ItemIds
        {
            get { return _itemIds; }
        }

        public IReadOnlyList<string> DiscoveredItemIds
        {
            get { return _discoveredItemIds; }
        }

        public int TotalDiceCount
        {
            get
            {
                int total = 0;
                foreach (int count in _diceCountsById.Values)
                {
                    total += count;
                }

                return total;
            }
        }

        public static GameState CreateNew(BalanceTable balance)
        {
            var diceCountsById = new Dictionary<string, int> { { balance.StartDiceId, balance.StartDiceCount } };
            return new GameState(
                balance.StartGold,
                totalEarnedGold: 0,
                bestRollGold: 0,
                rollCount: 0,
                playTimeSeconds: 0,
                isCleared: false,
                diceCountsById,
                new Dictionary<string, int>(),
                new List<string>(),
                ItemOwnership.Empty());
        }

        public static GameState FromSaveData(SaveData saveData)
        {
            var diceCountsById = new Dictionary<string, int>();
            foreach (DiceCountEntry entry in saveData.DiceCounts ?? new DiceCountEntry[0])
            {
                diceCountsById[entry.DiceId] = entry.Count;
            }

            var upgradeLevelsById = new Dictionary<string, int>();
            foreach (UpgradeLevelEntry entry in saveData.UpgradeLevels ?? new UpgradeLevelEntry[0])
            {
                upgradeLevelsById[entry.UpgradeId] = entry.Level;
            }

            return new GameState(
                saveData.Gold,
                saveData.TotalEarnedGold,
                saveData.BestRollGold,
                saveData.RollCount,
                saveData.PlayTimeSeconds,
                saveData.IsCleared,
                diceCountsById,
                upgradeLevelsById,
                new List<string>(saveData.AugmentIds ?? new string[0]),
                ItemOwnership.FromSaveData(saveData));
        }

        public void ApplyRollGold(double rollGold, bool isClearReached)
        {
            Gold += rollGold;
            TotalEarnedGold += rollGold;
            BestRollGold = Math.Max(BestRollGold, rollGold);
            RollCount++;
            IsCleared |= isClearReached;

            OnGoldChanged?.Invoke(Gold);
            OnStateChanged?.Invoke();
        }

        public void AddDice(string diceId, int count)
        {
            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "추가할 주사위 수는 1 이상이어야 한다.");
            }

            _diceCountsById[diceId] = GetDiceCount(diceId) + count;

            OnDiceCountChanged?.Invoke(TotalDiceCount);
            OnStateChanged?.Invoke();
        }

        public void ApplyDicePurchase(double totalPrice, IReadOnlyList<string> purchasedDiceIds)
        {
            if (totalPrice > Gold)
            {
                throw new InvalidOperationException($"골드({Gold})가 구매 가격({totalPrice})보다 적다.");
            }

            Gold -= totalPrice;
            foreach (string diceId in purchasedDiceIds)
            {
                _diceCountsById[diceId] = GetDiceCount(diceId) + 1;
            }

            OnGoldChanged?.Invoke(Gold);
            OnDiceCountChanged?.Invoke(TotalDiceCount);
            OnStateChanged?.Invoke();
        }

        // 매 프레임 불려서 저장 신호(OnStateChanged)를 내지 않는다. 다른 변경을 저장할 때 함께 저장된다.
        public void AddPlayTime(double seconds)
        {
            PlayTimeSeconds += seconds;
        }

        public void ApplyDiceGrant(DiceGrant grant)
        {
            foreach (string diceId in grant.AddedDiceIds)
            {
                _diceCountsById[diceId] = GetDiceCount(diceId) + 1;
            }

            PromoteDice(grant.Promotions);

            OnDiceCountChanged?.Invoke(TotalDiceCount);
            OnStateChanged?.Invoke();
        }

        public void ApplyDiceRankUpPurchase(double totalPrice, IReadOnlyList<DicePromotion> promotions)
        {
            if (totalPrice > Gold)
            {
                throw new InvalidOperationException($"골드({Gold})가 승급 가격({totalPrice})보다 적다.");
            }

            Gold -= totalPrice;
            PromoteDice(promotions);

            OnGoldChanged?.Invoke(Gold);
            OnDiceCountChanged?.Invoke(TotalDiceCount);
            OnStateChanged?.Invoke();
        }

        public void ApplyUpgradePurchase(string upgradeId, double cost)
        {
            if (cost > Gold)
            {
                throw new InvalidOperationException($"골드({Gold})가 강화 비용({cost})보다 적다.");
            }

            Gold -= cost;
            int level = GetUpgradeLevel(upgradeId) + 1;
            _upgradeLevelsById[upgradeId] = level;

            OnGoldChanged?.Invoke(Gold);
            OnUpgradeLevelChanged?.Invoke(upgradeId, level);
            OnStateChanged?.Invoke();
        }

        public void AddAugment(string augmentId)
        {
            _augmentIds.Add(augmentId);

            OnAugmentAdded?.Invoke(augmentId);
            OnStateChanged?.Invoke();
        }

        // 선물 상자 하나를 받았다(아이템을 가졌든 포기했든). 받은 아이템은 모두 도감에 남는다.
        public void ClaimGift(IReadOnlyList<string> shownItemIds, string keptItemId, int replacedSlot)
        {
            foreach (string itemId in shownItemIds)
            {
                if (!_discoveredItemIds.Contains(itemId))
                {
                    _discoveredItemIds.Add(itemId);
                }
            }

            if (keptItemId != null)
            {
                PutItemInSlot(keptItemId, replacedSlot);
            }

            ClaimedGiftCount++;
            OnItemsChanged?.Invoke();
            OnStateChanged?.Invoke();
        }

        // 도감을 다 채운 뒤 원하는 아이템을 바로 끼운다. 선물 상자를 연 것이 아니라 받은 선물 수는 그대로다.
        public void EquipItem(string itemId, int replacedSlot)
        {
            PutItemInSlot(itemId, replacedSlot);
            OnItemsChanged?.Invoke();
            OnStateChanged?.Invoke();
        }

        // 굴림 밖에서 받는 골드(디버그 치트, POT OF GOLD). 굴림으로 번 골드가 아니라서 누적 획득 골드(증강 조건)에는 넣지 않는다.
        public void GrantGold(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "지급할 골드는 0보다 커야 한다.");
            }

            Gold += amount;

            OnGoldChanged?.Invoke(Gold);
            OnStateChanged?.Invoke();
        }

        private void PromoteDice(IReadOnlyList<DicePromotion> promotions)
        {
            foreach (DicePromotion promotion in promotions)
            {
                _diceCountsById[promotion.FromDiceId] = GetDiceCount(promotion.FromDiceId) - 1;
                _diceCountsById[promotion.ToDiceId] = GetDiceCount(promotion.ToDiceId) + 1;
            }
        }

        private void PutItemInSlot(string itemId, int replacedSlot)
        {
            if (replacedSlot < 0)
            {
                _itemIds.Add(itemId);
                return;
            }

            if (replacedSlot >= _itemIds.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(replacedSlot), replacedSlot, "없는 인벤토리 슬롯을 바꾸려고 했다.");
            }

            _itemIds[replacedSlot] = itemId;
        }

        public int GetDiceCount(string diceId)
        {
            return _diceCountsById.TryGetValue(diceId, out int count) ? count : 0;
        }

        public int GetUpgradeLevel(string upgradeId)
        {
            return _upgradeLevelsById.TryGetValue(upgradeId, out int level) ? level : 0;
        }

        public SaveData ToSaveData()
        {
            var diceCounts = new List<DiceCountEntry>(_diceCountsById.Count);
            foreach (KeyValuePair<string, int> pair in _diceCountsById)
            {
                diceCounts.Add(new DiceCountEntry { DiceId = pair.Key, Count = pair.Value });
            }

            var upgradeLevels = new List<UpgradeLevelEntry>(_upgradeLevelsById.Count);
            foreach (KeyValuePair<string, int> pair in _upgradeLevelsById)
            {
                upgradeLevels.Add(new UpgradeLevelEntry { UpgradeId = pair.Key, Level = pair.Value });
            }

            return new SaveData
            {
                Version = SaveData.CurrentVersion,
                Gold = Gold,
                TotalEarnedGold = TotalEarnedGold,
                BestRollGold = BestRollGold,
                RollCount = RollCount,
                PlayTimeSeconds = PlayTimeSeconds,
                IsCleared = IsCleared,
                DiceCounts = diceCounts.ToArray(),
                UpgradeLevels = upgradeLevels.ToArray(),
                AugmentIds = _augmentIds.ToArray(),
                ItemIds = _itemIds.ToArray(),
                DiscoveredItemIds = _discoveredItemIds.ToArray(),
                ClaimedGiftCount = ClaimedGiftCount,
            };
        }
    }
}
