using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    public sealed class ComboEvaluator
    {
        private const int NoStraightIndex = -1;

        private readonly List<IComboRule> _rules = new List<IComboRule>();
        private readonly bool _isStraightStacked;

        public ComboEvaluator(ComboTable comboTable, ComboRuleRegistry ruleRegistry)
        {
            foreach (ComboRow combo in comboTable.Combos)
            {
                _rules.Add(ruleRegistry.CreateRule(combo));
            }

            _isStraightStacked = comboTable.StraightStack;
        }

        public List<ComboHit> FindCombos(DiceFaceCounts faceCounts)
        {
            var hits = new List<ComboHit>();
            foreach (IComboRule rule in _rules)
            {
                ComboHit hit = rule.Evaluate(faceCounts);
                if (hit.IsHit)
                {
                    hits.Add(hit);
                }
            }

            if (!_isStraightStacked)
            {
                KeepOnlyBestStraight(hits);
            }

            return hits;
        }

        private static void KeepOnlyBestStraight(List<ComboHit> hits)
        {
            int bestIndex = NoStraightIndex;
            for (int index = 0; index < hits.Count; index++)
            {
                if (IsStraight(hits[index]) && (bestIndex == NoStraightIndex || hits[index].Bonus > hits[bestIndex].Bonus))
                {
                    bestIndex = index;
                }
            }

            for (int index = hits.Count - 1; index >= 0; index--)
            {
                if (index != bestIndex && IsStraight(hits[index]))
                {
                    hits.RemoveAt(index);
                }
            }
        }

        private static bool IsStraight(ComboHit hit)
        {
            return hit.Combo.Kind == ComboKinds.Straight;
        }
    }
}
