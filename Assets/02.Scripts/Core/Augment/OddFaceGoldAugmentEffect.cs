using System;
using Game.Data;

namespace Game.Core
{
    public sealed class OddFaceGoldAugmentEffect : IAugmentEffect
    {
        public void Apply(AugmentRow augment, int stackCount, AugmentModifiers modifiers)
        {
            modifiers.MultiplyOddFaceGold(Math.Pow(augment.Value, stackCount));
        }
    }
}
