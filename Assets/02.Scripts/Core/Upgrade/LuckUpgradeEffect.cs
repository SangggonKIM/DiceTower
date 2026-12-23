using Game.Data;

namespace Game.Core
{
    public sealed class LuckUpgradeEffect : IUpgradeEffect
    {
        public void Apply(UpgradeRow upgrade, int level, UpgradeModifiers modifiers)
        {
            modifiers.LuckWeightMultiplier *= 1 + upgrade.ValuePerLevel * level;
        }
    }
}
