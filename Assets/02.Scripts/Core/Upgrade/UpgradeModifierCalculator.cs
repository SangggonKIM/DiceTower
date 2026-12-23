using Game.Data;

namespace Game.Core
{
    // 강화 레벨은 구매 때만 바뀌고 행이 몇 개뿐이라, 캐시 없이 필요할 때마다 다시 계산한다.
    public sealed class UpgradeModifierCalculator : IUpgradeModifierSource
    {
        private readonly GameState _state;
        private readonly UpgradeRow[] _upgrades;
        private readonly UpgradeEffectRegistry _effectRegistry;

        public UpgradeModifierCalculator(GameState state, UpgradeTable upgradeTable, UpgradeEffectRegistry effectRegistry)
        {
            _state = state;
            _upgrades = upgradeTable.Upgrades;
            _effectRegistry = effectRegistry;
        }

        public UpgradeModifiers CalculateModifiers()
        {
            var modifiers = new UpgradeModifiers();
            foreach (UpgradeRow upgrade in _upgrades)
            {
                _effectRegistry.FindEffect(upgrade).Apply(upgrade, _state.GetUpgradeLevel(upgrade.Id), modifiers);
            }

            return modifiers;
        }
    }
}
