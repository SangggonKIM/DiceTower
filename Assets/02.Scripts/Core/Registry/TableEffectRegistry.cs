using System;
using System.Collections.Generic;

namespace Game.Core
{
    // 테이블 Effect 문자열 → 효과 구현체 매핑. 구체 레지스트리는 생성자에서 Register만 한다.
    public abstract class TableEffectRegistry<TEffect>
    {
        private readonly Dictionary<string, TEffect> _effectByName = new Dictionary<string, TEffect>();

        protected void Register(string effectName, TEffect effect)
        {
            _effectByName.Add(effectName, effect);
        }

        protected TEffect FindRegisteredEffect(string effectName, string rowId)
        {
            if (!_effectByName.TryGetValue(effectName, out TEffect effect))
            {
                throw new ArgumentException($"효과 구현이 없는 행: {effectName} ({rowId})");
            }

            return effect;
        }
    }
}
