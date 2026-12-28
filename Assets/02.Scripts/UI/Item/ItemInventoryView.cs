using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using Game.Outgame.Item;
using UnityEngine;

namespace Game.UI
{
    // 기획서 19-4절 인벤토리(구매 버튼 아래 칸). 아이템 아이콘, LUCKY 7 카운터, POT OF GOLD 진행 바를 그리고
    // 굴림에서 발동한 아이템 칸을 튀게 한다. 칸에 마우스를 올리면 이름·설명을 보여 준다.
    public sealed class ItemInventoryView : ViewBase, IItemSlotPositions
    {
        private const string CounterSeparator = "/";
        private const int NoHoveredSlot = -1;

        [SerializeField] private ItemSlotView[] _slots;
        [Tooltip("_slots와 같은 차례.")]
        [SerializeField] private ItemSlotDecorView[] _slotDecors;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _tooltipLightColor = Color.yellow;

        private ItemManager _itemManager;
        private IItemIconLookup _iconLookup;
        private RollService _rollService;
        private GameState _state;
        private IPotOfGoldEvents _potOfGold;
        private int _hoveredSlot = NoHoveredSlot;
        private bool _hasRendered;

        public void Construct(ItemManager itemManager, IItemIconLookup iconLookup, RollService rollService, GameState state, IPotOfGoldEvents potOfGold)
        {
            _itemManager = itemManager;
            _iconLookup = iconLookup;
            _rollService = rollService;
            _state = state;
            _potOfGold = potOfGold;
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                _slots[slot].Bind(slot, null, ShowTooltip);
            }

            _tooltip.Hide();
            CompleteBinding();
        }

        public bool TryFindSlotPosition(ItemRow item, out Vector3 position)
        {
            foreach (ItemSlotView slot in _slots)
            {
                if (slot.Item == item)
                {
                    position = slot.transform.position;
                    return true;
                }
            }

            position = Vector3.zero;
            return false;
        }

        protected override void Subscribe()
        {
            _itemManager.OnInventoryChanged += RenderSlots;
            _rollService.OnRollCompleted += PulseTriggeredSlots;
            _potOfGold.OnInterestPaid += PulseInterestSlot;
            RenderSlots();
        }

        protected override void Unsubscribe()
        {
            _itemManager.OnInventoryChanged -= RenderSlots;
            _rollService.OnRollCompleted -= PulseTriggeredSlots;
            _potOfGold.OnInterestPaid -= PulseInterestSlot;
        }

        private void Update()
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                bool isEarning = _slots[slot].Item != null && _slots[slot].Item == _potOfGold.InterestItem;
                _slotDecors[slot].ShowProgressBack(isEarning);
                if (isEarning)
                {
                    _slots[slot].ShowProgress(true, _potOfGold.Progress);
                }
            }
        }

        private void RenderSlots()
        {
            List<ItemRow> ownedItems = _itemManager.ListOwnedItems();
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                bool isUsable = slot < _itemManager.InventorySize;
                _slots[slot].gameObject.SetActive(isUsable);
                ItemRow owned = slot < ownedItems.Count ? ownedItems[slot] : null;
                bool isNewlySeated = _hasRendered && owned != null && owned != _slots[slot].Item;
                _slots[slot].Render(owned, owned == null ? null : _iconLookup.FindIcon(owned));
                _slotDecors[slot].ShowFilled(owned != null);
                if (isNewlySeated)
                {
                    _slotDecors[slot].PlaySeat();
                }
            }

            _hasRendered = true;
            RenderRollCounters();
            RefreshTooltip();
        }

        private void RenderRollCounters()
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                ItemRow item = _slots[slot].Item;
                bool hasCounter = item != null && item.Effect == ItemEffects.EveryNthRollGoldMult;
                _slotDecors[slot].ShowCounterPlate(hasCounter);
                if (hasCounter)
                {
                    _slots[slot].ShowCounter(_state.RollCount % item.Count + CounterSeparator + item.Count);
                }
            }
        }

        private void PulseTriggeredSlots(RollResult result)
        {
            RenderRollCounters();
            foreach (ItemTrigger trigger in result.ItemTriggers)
            {
                PulseSlotOf(trigger.Item);
            }
        }

        private void PulseInterestSlot(ItemRow item, double interest)
        {
            PulseSlotOf(item);
        }

        private void PulseSlotOf(ItemRow item)
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                if (_slots[slot].Item == item)
                {
                    _slots[slot].Pulse();
                    _slotDecors[slot].Flash();
                }
            }
        }

        private void ShowTooltip(int slot, bool isHovered)
        {
            _hoveredSlot = isHovered ? slot : NoHoveredSlot;
            RefreshTooltip();
        }

        private void RefreshTooltip()
        {
            ItemRow hoveredItem = _hoveredSlot != NoHoveredSlot ? _slots[_hoveredSlot].Item : null;
            if (hoveredItem == null)
            {
                _tooltip.Hide();
                return;
            }

            _tooltip.Show(hoveredItem.Name, hoveredItem.Description, _tooltipLightColor, (RectTransform)_slots[_hoveredSlot].transform);
        }
    }
}
