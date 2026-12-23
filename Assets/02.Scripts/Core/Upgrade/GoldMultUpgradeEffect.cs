using System;
using Game.Data;

namespace Game.Core
{
    public sealed class GoldMultUpgradeEffect : IUpgradeEffect
    {
        public void Apply(UpgradeRow upgrade, int level, UpgradeModifiers modifiers)
        {
            modifiers.GoldMultiplier *= Math.Pow(upgrade.ValuePerLevel, level);
        }
    }
}
