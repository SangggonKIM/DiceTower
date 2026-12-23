using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 보유 아이템은 최대 몇 개뿐이라 캐시 없이 필요할 때마다 다시 계산한다.
    public sealed class ItemModifierCalculator : IItemModifierSource
    {
        private readonly GameState _state;
        private readonly Dictionary<string, ItemRow> _itemById = new Dictionary<string, ItemRow>();
        private readonly ItemEffectRegistry _effectRegistry;

        public ItemModifierCalculator(GameState state, ItemTable itemTable, ItemEffectRegistry effectRegistry)
        {
            _state = state;
            _effectRegistry = effectRegistry;
            foreach (ItemRow item in itemTable.Items)
            {
                _itemById[item.Id] = item;
            }
        }

        public ItemModifiers CalculateModifiers()
        {
            var modifiers = new ItemModifiers();
            foreach (string itemId in _state.ItemIds)
            {
                ItemRow item = FindItem(itemId);
                _effectRegistry.FindEffect(item).Apply(item, modifiers);
            }

            return modifiers;
        }

        private ItemRow FindItem(string itemId)
        {
            if (!_itemById.TryGetValue(itemId, out ItemRow item))
            {
                throw new InvalidOperationException($"ItemTable에 없는 보유 아이템: {itemId}");
            }

            return item;
        }
    }
}
