using Game.Common;
using System.Text;
using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 6절 내역 순서: SUM → PERFECT DICE → 족보들 → COMBO → GOLD → MILESTONE → 흔들기 → TOTAL
    public sealed class RollResultView : ViewBase
    {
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
            if (result.PerfectDieCount > 0)
            {
                _breakdownBuilder.AppendLine("PERFECT DICE " + result.PerfectDieCount);
            }
            foreach (ComboHit combo in result.Combos)
            {
                string hitCountSuffix = combo.HitCount > 1 ? " x" + combo.HitCount : "";
                _breakdownBuilder.AppendLine(combo.Combo.Name + hitCountSuffix + " +" + NumberFormatter.FormatMultiplier(combo.Bonus));
            }

            _breakdownBuilder.AppendLine("COMBO x" + NumberFormatter.FormatMultiplier(result.ComboMultiplier));
            _breakdownBuilder.AppendLine("GOLD x" + NumberFormatter.FormatMultiplier(result.GoldMultiplier));
            _breakdownBuilder.AppendLine("MILESTONE x" + NumberFormatter.FormatMultiplier(result.MilestoneMultiplier));
            if (result.Shake.IsCharged)
            {
                _breakdownBuilder.AppendLine("SHAKE x" + NumberFormatter.FormatMultiplier(result.Shake.GoldMultiplier));
            }
            if (result.DiceGrant.AddedDiceIds.Count > 0)
            {
                _breakdownBuilder.AppendLine("GENESIS +" + result.DiceGrant.AddedDiceIds.Count + " DICE");
            }

            if (result.DiceGrant.Promotions.Count > 0)
            {
                _breakdownBuilder.AppendLine("RANK UP " + result.DiceGrant.Promotions.Count);
            }

            _breakdownText.text = _breakdownBuilder.ToString();
        }
    }
}
