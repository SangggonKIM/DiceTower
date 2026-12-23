using Game.Data;

namespace Game.Core
{
    public interface IUpgradeEffect
    {
        void Apply(UpgradeRow upgrade, int level, UpgradeModifiers modifiers);
    }
}
