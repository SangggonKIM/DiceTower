using System;
using Game.Data;

namespace Game.Core
{
    public sealed class ComboBonusAugmentEffect : IAugmentEffect
    {
        public void Apply(AugmentRow augment, int stackCount, AugmentModifiers modifiers)
        {
            double factor = Math.Pow(augment.Value, stackCount);
            foreach (string comboId in augment.Targets)
            {
                modifiers.MultiplyComboBonus(comboId, factor);
            }
        }
    }
}
