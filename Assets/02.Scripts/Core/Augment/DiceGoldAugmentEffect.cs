using System;
using Game.Data;

namespace Game.Core
{
    public sealed class DiceGoldAugmentEffect : IAugmentEffect
    {
        public void Apply(AugmentRow augment, int stackCount, AugmentModifiers modifiers)
        {
            double factor = Math.Pow(augment.Value, stackCount);
            foreach (string diceId in augment.Targets)
            {
                modifiers.MultiplyDiceGold(diceId, factor);
            }
        }
    }
}
