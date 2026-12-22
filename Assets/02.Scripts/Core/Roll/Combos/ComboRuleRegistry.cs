using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 테이블 Kind 문자열 → 판정 구현체 매핑은 여기 한 곳에서만 한다. 새 족보 종류는 여기에 한 줄 추가한다.
    public sealed class ComboRuleRegistry
    {
        private readonly Dictionary<string, Func<ComboRow, IComboRule>> _ruleFactoryByKind =
            new Dictionary<string, Func<ComboRow, IComboRule>>
            {
                { ComboKinds.Group, combo => new GroupComboRule(combo) },
                { ComboKinds.Yacht, combo => new YachtComboRule(combo) },
                { ComboKinds.FullHouse, combo => new FullHouseComboRule(combo) },
                { ComboKinds.Straight, combo => new StraightComboRule(combo) },
                { ComboKinds.AllSame, combo => new AllSameComboRule(combo) },
            };

        public IComboRule CreateRule(ComboRow combo)
        {
            if (!_ruleFactoryByKind.TryGetValue(combo.Kind, out Func<ComboRow, IComboRule> createRule))
            {
                throw new ArgumentException($"판정 구현이 없는 족보 종류: {combo.Kind} ({combo.Id})");
            }

            return createRule(combo);
        }
    }
}
