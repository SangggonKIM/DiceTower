using Game.Data;

namespace Game.Core
{
    public sealed class ComboBonusUpgradeEffect : IUpgradeEffect
    {
        public void Apply(UpgradeRow upgrade, int level, UpgradeModifiers modifiers)
        {
            modifiers.ComboBonusMultiplier *= 1 + upgrade.ValuePerLevel * level;
        }
    }
}
