using System;
using Game.Data;

namespace Game.Core
{
    // 레벨 0 = 잠김. Lv1 간격 = BaseValue, 이후 레벨마다 ValuePerLevel만큼 줄고 MinValue 아래로는 내려가지 않는다.
    public sealed class AutoRollUpgradeEffect : IUpgradeEffect
    {
        private const int FirstUnlockedLevel = 1;

        public void Apply(UpgradeRow upgrade, int level, UpgradeModifiers modifiers)
        {
            if (level < FirstUnlockedLevel)
            {
                return;
            }

            modifiers.IsAutoRollUnlocked = true;
            modifiers.AutoRollIntervalSeconds = Math.Max(
                upgrade.MinValue,
                upgrade.BaseValue - upgrade.ValuePerLevel * (level - FirstUnlockedLevel));
        }
    }
}
