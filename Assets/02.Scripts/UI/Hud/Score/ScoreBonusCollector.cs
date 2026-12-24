using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 굴림 결과에서 점수를 올린 보너스만 골라 약한 것부터 센 것 순서로 줄 세운다. x1 배율은 점수가 오르지 않아서 뺀다.
    public sealed class ScoreBonusCollector
    {
        private const double NoMultiplier = 1;

        private readonly ComboTable _comboTable;
        private readonly Color _itemLineColor;

        public ScoreBonusCollector(ComboTable comboTable, Color itemLineColor)
        {
            _comboTable = comboTable;
            _itemLineColor = itemLineColor;
        }

        public List<ScoreBonus> CollectBonuses(RollResult result)
        {
            var bonuses = new List<ScoreBonus>();
            AddCombos(bonuses, result);
            AddMultiplier(bonuses, "GOLD", result.GoldMultiplier);
            AddMultiplier(bonuses, "MILESTONE", result.MilestoneMultiplier);
            AddMultiplier(bonuses, "SHAKE", result.Shake.GoldMultiplier);
            AddItems(bonuses, result.ItemTriggers);
            return bonuses.OrderBy(bonus => bonus.Strength).ToList();
        }

        // COMBO+ 강화분을 족보마다 나눠 담아, 줄에 보이는 값을 다 더하면 정확히 ComboMultiplier가 되게 한다.
        private void AddCombos(List<ScoreBonus> bonuses, RollResult result)
        {
            double totalBonus = result.Combos.Sum(combo => combo.Bonus);
            foreach (ComboHit combo in result.Combos)
            {
                double addedMultiplier = (result.ComboMultiplier - NoMultiplier) * combo.Bonus / totalBonus;
                ComboTier tier = _comboTable.FindTier(combo.Bonus);
                string hitCountSuffix = combo.HitCount > 1 ? " x" + combo.HitCount : string.Empty;
                string label = combo.Combo.Name.ToUpperInvariant() + hitCountSuffix;
                var line = new BreakdownLine(label, "+" + NumberFormatter.FormatMultiplier(addedMultiplier), ParseColor(tier.Color));
                bonuses.Add(ScoreBonus.AddCombo(addedMultiplier, line, tier));
            }
        }

        private void AddMultiplier(List<ScoreBonus> bonuses, string label, double multiplier)
        {
            if (multiplier > NoMultiplier)
            {
                ComboTier tier = FindMultiplierTier(multiplier);
                bonuses.Add(CreateMultiplier(label, multiplier, tier, ParseColor(tier.Color)));
            }
        }

        private void AddItems(List<ScoreBonus> bonuses, IReadOnlyList<ItemTrigger> itemTriggers)
        {
            foreach (ItemTrigger trigger in itemTriggers)
            {
                if (trigger.IsRollMultiplier)
                {
                    ComboTier tier = FindMultiplierTier(trigger.RollMultiplier);
                    bonuses.Add(CreateMultiplier(trigger.Item.Name, trigger.RollMultiplier, tier, _itemLineColor));
                }
            }
        }

        private ComboTier FindMultiplierTier(double multiplier)
        {
            return _comboTable.FindTier(multiplier - NoMultiplier);
        }

        private static ScoreBonus CreateMultiplier(string label, double multiplier, ComboTier tier, Color color)
        {
            var line = new BreakdownLine(label, "x" + NumberFormatter.FormatMultiplier(multiplier), color);
            return ScoreBonus.Multiply(multiplier, line, tier);
        }

        private static Color ParseColor(string htmlColor)
        {
            return ColorUtility.TryParseHtmlString(htmlColor, out Color color) ? color : Color.white;
        }
    }
}
