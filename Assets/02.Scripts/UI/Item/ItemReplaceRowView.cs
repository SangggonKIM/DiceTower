using System;
using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 인벤토리가 가득 찼을 때 바꿀 칸을 고르는 보유 아이템 줄. 획득 카드와 도감이 같이 쓴다.
    public sealed class ItemReplaceRowView : MonoBehaviour
    {
        [SerializeField] private ItemSlotView[] _slots;

        public void Bind(Action<int> slotClicked, Action<int, bool> slotHovered)
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                _slots[slot].Bind(slot, slotClicked, slotHovered);
            }
        }

        public void Render(IReadOnlyList<ItemRow> ownedItems, IItemIconLookup iconLookup, bool isReplaceable)
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                ItemRow owned = slot < ownedItems.Count ? ownedItems[slot] : null;
                _slots[slot].Render(owned, owned == null ? null : iconLookup.FindIcon(owned));
                _slots[slot].SetInteractable(isReplaceable && owned != null);
            }
        }

        public ItemSlotView GetSlot(int slot)
        {
            return _slots[slot];
        }

        public ItemRow FindItem(int slot)
        {
            return _slots[slot].Item;
        }
    }
}
