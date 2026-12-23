using System;
using Game.Data;

namespace Game.Core
{
    public sealed class GiftBoostItemEffect : IItemEffect
    {
        public void Apply(ItemRow item, ItemModifiers modifiers)
        {
            modifiers.GiftThresholdMultiplier *= item.Ratio;
            modifiers.GiftChoiceCount = Math.Max(modifiers.GiftChoiceCount, item.Count);
        }
    }
}
