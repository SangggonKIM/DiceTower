using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 테이블 Effect 문자열 → 효과 구현체 매핑은 여기 한 곳에서만 한다. 새 강화 효과는 여기에 한 줄 추가한다.
    public sealed class UpgradeEffectRegistry
    {
        private readonly Dictionary<string, IUpgradeEffect> _effectByName = new Dictionary<string, IUpgradeEffect>
        {
            { UpgradeEffects.PipBonus, new PipBonusUpgradeEffect() },
            { UpgradeEffects.GoldMult, new GoldMultUpgradeEffect() },
            { UpgradeEffects.Luck, new LuckUpgradeEffect() },
            { UpgradeEffects.ComboBonus, new ComboBonusUpgradeEffect() },
            { UpgradeEffects.AutoRoll, new AutoRollUpgradeEffect() },
        };

        public IUpgradeEffect FindEffect(UpgradeRow upgrade)
        {
            if (!_effectByName.TryGetValue(upgrade.Effect, out IUpgradeEffect effect))
            {
                throw new ArgumentException($"효과 구현이 없는 강화: {upgrade.Effect} ({upgrade.Id})");
            }

            return effect;
        }
    }
}
