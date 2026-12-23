using Game.Data;

namespace Game.Core
{
    public sealed class PipBonusUpgradeEffect : IUpgradeEffect
    {
        public void Apply(UpgradeRow upgrade, int level, UpgradeModifiers modifiers)
        {
            modifiers.PipBonus += upgrade.ValuePerLevel * level;
        }
    }
}
