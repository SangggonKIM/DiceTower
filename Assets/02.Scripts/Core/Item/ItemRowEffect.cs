using System;
using Game.Data;

namespace Game.Core
{
    // 행 값을 ItemModifiers 한 칸에 옮기기만 하는 효과. 실제 계산은 그 칸을 읽는 곳(ItemRollPlanner 등)이 한다.
    public sealed class ItemRowEffect : IItemEffect
    {
        private readonly Action<ItemRow, ItemModifiers> _applyToModifiers;

        public ItemRowEffect(Action<ItemRow, ItemModifiers> applyToModifiers)
        {
            _applyToModifiers = applyToModifiers;
        }

        public void Apply(ItemRow item, ItemModifiers modifiers)
        {
            _applyToModifiers(item, modifiers);
        }
    }
}
