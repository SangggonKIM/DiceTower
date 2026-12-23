using System;
using Game.Data;

namespace Game.Core
{
    // 강화 효과 위에 아이템(FOUR-LEAF, AUTO LEVER)을 얹는다. 강화 값을 읽는 곳은 이 구현을 주입받아 아이템을 따로 알 필요가 없다.
    public sealed class ItemAdjustedUpgradeModifierSource : IUpgradeModifierSource
    {
        private readonly IUpgradeModifierSource _upgradeModifierSource;
        private readonly IItemModifierSource _itemModifierSource;

        public ItemAdjustedUpgradeModifierSource(IUpgradeModifierSource upgradeModifierSource, IItemModifierSource itemModifierSource)
        {
            _upgradeModifierSource = upgradeModifierSource;
            _itemModifierSource = itemModifierSource;
        }

        public UpgradeModifiers CalculateModifiers()
        {
            UpgradeModifiers upgrades = _upgradeModifierSource.CalculateModifiers();
            ItemModifiers items = _itemModifierSource.CalculateModifiers();
            upgrades.LuckWeightMultiplier *= items.RareWeightMultiplier;
            ApplyAutoRollBoost(upgrades, items.AutoRollBoost);
            return upgrades;
        }

        private static void ApplyAutoRollBoost(UpgradeModifiers upgrades, ItemRow autoRollBoost)
        {
            if (autoRollBoost == null)
            {
                return;
            }

            double baseInterval = upgrades.IsAutoRollUnlocked ? upgrades.AutoRollIntervalSeconds : autoRollBoost.Seconds;
            upgrades.IsAutoRollUnlocked = true;
            upgrades.AutoRollIntervalSeconds = Math.Max(autoRollBoost.MinSeconds, baseInterval * autoRollBoost.Ratio);
        }
    }
}
