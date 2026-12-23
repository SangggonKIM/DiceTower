using Game.Data;

namespace Game.Core
{
    // 새 강화 효과는 생성자에 한 줄 추가한다.
    public sealed class UpgradeEffectRegistry : TableEffectRegistry<IUpgradeEffect>
    {
        public UpgradeEffectRegistry()
        {
            Register(UpgradeEffects.PipBonus, new PipBonusUpgradeEffect());
            Register(UpgradeEffects.GoldMult, new GoldMultUpgradeEffect());
            Register(UpgradeEffects.Luck, new LuckUpgradeEffect());
            Register(UpgradeEffects.ComboBonus, new ComboBonusUpgradeEffect());
            Register(UpgradeEffects.AutoRoll, new AutoRollUpgradeEffect());
        }

        public IUpgradeEffect FindEffect(UpgradeRow upgrade)
        {
            return FindRegisteredEffect(upgrade.Effect, upgrade.Id);
        }
    }
}
