using System;
using Game.Data;

namespace Game.Core
{
    public sealed class EvenFaceGoldAugmentEffect : IAugmentEffect
    {
        public void Apply(AugmentRow augment, int stackCount, AugmentModifiers modifiers)
        {
            modifiers.MultiplyEvenFaceGold(Math.Pow(augment.Value, stackCount));
        }
    }
}
