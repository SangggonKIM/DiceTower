using System.Text;
using Game.Common;
using Game.Core;
using Game.Data;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 3절 5번 위쪽: 주사위 종류별 등장 확률(LUCK 강화 반영)과 현재·다음 마일스톤 배율.
    public sealed class DropRatesView : ViewBase
    {
        private const string MilestonePrefix = "MILESTONE x";
        private const string NextMilestonePrefix = "NEXT @";
        private const string NextMilestoneSuffix = " DICE: x";
        private const string TubFullLabel = "TUB FULL - RANK UP!";

        [SerializeField] private TMP_Text _diceNamesText;
        [SerializeField] private TMP_Text _probabilitiesText;
        [SerializeField] private TMP_Text _milestoneText;

        private readonly StringBuilder _namesBuilder = new StringBuilder();
        private readonly StringBuilder _probabilitiesBuilder = new StringBuilder();
        private GameState _state;
        private DiceKindRoller _diceKindRoller;
        private MilestoneSettings _milestone;
        private int _maxDiceCount;

        public void Construct(GameState state, DiceKindRoller diceKindRoller, MilestoneSettings milestone, int maxDiceCount)
        {
            _state = state;
            _diceKindRoller = diceKindRoller;
            _milestone = milestone;
            _maxDiceCount = maxDiceCount;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnUpgradeLevelChanged += RenderDropRates;
            _state.OnDiceCountChanged += RenderMilestone;
            RenderDropRates(null, 0);
            RenderMilestone(_state.TotalDiceCount);
        }

        protected override void Unsubscribe()
        {
            _state.OnUpgradeLevelChanged -= RenderDropRates;
            _state.OnDiceCountChanged -= RenderMilestone;
        }

        private void RenderDropRates(string upgradeId, int level)
        {
            _namesBuilder.Clear();
            _probabilitiesBuilder.Clear();
            foreach (DiceDropRate dropRate in _diceKindRoller.CalculateDropRates())
            {
                string colorTag = "<color=" + dropRate.Dice.Color + ">";
                _namesBuilder.Append(colorTag).Append(dropRate.Dice.Name.ToUpperInvariant()).Append("</color>\n");
                _probabilitiesBuilder.Append(colorTag).Append(NumberFormatter.FormatPercent(dropRate.Probability)).Append("</color>\n");
            }

            _diceNamesText.text = _namesBuilder.ToString();
            _probabilitiesText.text = _probabilitiesBuilder.ToString();
        }

        private void RenderMilestone(int totalDiceCount)
        {
            double currentMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(totalDiceCount, _milestone);
            if (totalDiceCount >= _maxDiceCount)
            {
                _milestoneText.text = MilestonePrefix + NumberFormatter.FormatMultiplier(currentMultiplier) + "\n" + TubFullLabel;
                return;
            }

            int nextDiceCount = EconomyCalculator.CalculateNextMilestoneDiceCount(totalDiceCount, _milestone);
            double nextMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(nextDiceCount, _milestone);
            _milestoneText.text = MilestonePrefix + NumberFormatter.FormatMultiplier(currentMultiplier) + "\n"
                + NextMilestonePrefix + nextDiceCount + NextMilestoneSuffix + NumberFormatter.FormatMultiplier(nextMultiplier);
        }
    }
}
