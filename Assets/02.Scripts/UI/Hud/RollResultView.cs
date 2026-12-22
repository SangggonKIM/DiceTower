using System.Globalization;
using System.Text;
using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 6절 내역 순서: SUM → 족보들 → COMBO → MILESTONE → TOTAL
    public sealed class RollResultView : ViewBase
    {
        private const string MultiplierPattern = "0.##";

        [SerializeField] private TMP_Text _rollGoldText;
        [SerializeField] private TMP_Text _breakdownText;

        private readonly StringBuilder _breakdownBuilder = new StringBuilder();
        private RollService _rollService;

        public void Construct(RollService rollService)
        {
            _rollService = rollService;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollService.OnRollCompleted += RenderRollResult;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollCompleted -= RenderRollResult;
        }

        private void RenderRollResult(RollResult result)
        {
            _rollGoldText.text = "+" + NumberFormatter.Format(result.Gold);

            _breakdownBuilder.Clear();
            _breakdownBuilder.AppendLine("SUM " + NumberFormatter.Format(result.DiceScoreSum));
            foreach (ComboHit combo in result.Combos)
            {
                string hitCountSuffix = combo.HitCount > 1 ? " x" + combo.HitCount : "";
                _breakdownBuilder.AppendLine(combo.Combo.Name + hitCountSuffix + " +" + FormatMultiplier(combo.Bonus));
            }

            _breakdownBuilder.AppendLine("COMBO x" + FormatMultiplier(result.ComboMultiplier));
            _breakdownBuilder.AppendLine("MILESTONE x" + FormatMultiplier(result.MilestoneMultiplier));
            _breakdownText.text = _breakdownBuilder.ToString();
        }

        private static string FormatMultiplier(double multiplier)
        {
            return multiplier.ToString(MultiplierPattern, CultureInfo.InvariantCulture);
        }
    }
}
