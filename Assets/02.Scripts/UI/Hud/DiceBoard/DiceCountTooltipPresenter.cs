using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 점수판에 마우스를 올리면 세 숫자(보유, 다음 마일스톤까지, 최대)의 뜻을 한 번에 보인다.
    public sealed class DiceCountTooltipPresenter : ViewBase
    {
        [SerializeField] private HoverArea _scoreboardArea;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _lightColor = Color.white;

        private GameState _state;
        private MilestoneSettings _milestone;
        private int _maxDiceCount;

        public void Construct(GameState state, MilestoneSettings milestone, int maxDiceCount)
        {
            _state = state;
            _milestone = milestone;
            _maxDiceCount = maxDiceCount;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _scoreboardArea.OnHoverChanged += PopUpHovered;
            _state.OnDiceCountChanged += Refresh;
            PopUpHovered();
        }

        protected override void Unsubscribe()
        {
            _scoreboardArea.OnHoverChanged -= PopUpHovered;
            _state.OnDiceCountChanged -= Refresh;
            _tooltip.Hide();
        }

        private void PopUpHovered()
        {
            if (_scoreboardArea.IsHovered)
            {
                _tooltip.Show(DescribeOwned(_state.TotalDiceCount), DescribeGoals(_state.TotalDiceCount), _lightColor, _scoreboardArea.Rect);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        private void Refresh(int totalDiceCount)
        {
            if (_scoreboardArea.IsHovered)
            {
                _tooltip.ReplaceText(DescribeOwned(totalDiceCount), DescribeGoals(totalDiceCount));
            }
        }

        private static string DescribeOwned(int totalDiceCount)
        {
            return $"현재 보유 주사위 {totalDiceCount}개";
        }

        private string DescribeGoals(int totalDiceCount)
        {
            int nextDiceCount = EconomyCalculator.CalculateNextMilestoneDiceCount(totalDiceCount, _milestone);
            string milestoneGoal = nextDiceCount > _maxDiceCount
                ? "마일스톤을 모두 달성했다"
                : $"다음 마일스톤까지 {nextDiceCount - totalDiceCount}개";
            return $"{milestoneGoal}\n최대 주사위 {_maxDiceCount}개";
        }
    }
}
