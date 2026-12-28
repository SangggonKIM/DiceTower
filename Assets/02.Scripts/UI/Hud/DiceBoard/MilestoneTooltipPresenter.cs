using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 벨트 왼쪽(지금 상자)에 마우스를 올리면 현재 배수, 오른쪽(다음 상자)에 올리면 다음 배수를 보인다.
    // 상자 둘은 배달할 때마다 역할을 바꾸므로 상자가 아니라 자리에서 마우스를 받는다.
    public sealed class MilestoneTooltipPresenter : ViewBase
    {
        private const string CurrentName = "현재 배수 x";
        private const string NextName = "다음 배수 x";
        private const string LastName = "마지막 배수";
        private const string LastDescription = "모든 상자를 열었다";

        [SerializeField] private HoverArea _currentChestArea;
        [SerializeField] private HoverArea _nextChestArea;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _currentColor = Color.yellow;
        [SerializeField] private Color _nextColor = Color.cyan;

        private GameState _state;
        private MilestoneSettings _milestone;
        private IItemModifierSource _itemModifierSource;
        private int _maxDiceCount;

        private int NextDiceCount
        {
            get { return EconomyCalculator.CalculateNextMilestoneDiceCount(_state.TotalDiceCount, _milestone); }
        }

        public void Construct(GameState state, MilestoneSettings milestone, int maxDiceCount, IItemModifierSource itemModifierSource)
        {
            _state = state;
            _milestone = milestone;
            _maxDiceCount = maxDiceCount;
            _itemModifierSource = itemModifierSource;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _currentChestArea.OnHoverChanged += PopUpHovered;
            _nextChestArea.OnHoverChanged += PopUpHovered;
            _state.OnDiceCountChanged += RefreshByDice;
            _state.OnItemsChanged += Refresh;
            PopUpHovered();
        }

        protected override void Unsubscribe()
        {
            _currentChestArea.OnHoverChanged -= PopUpHovered;
            _nextChestArea.OnHoverChanged -= PopUpHovered;
            _state.OnDiceCountChanged -= RefreshByDice;
            _state.OnItemsChanged -= Refresh;
            _tooltip.Hide();
        }

        private void PopUpHovered()
        {
            if (_currentChestArea.IsHovered)
            {
                _tooltip.Show(DescribeCurrentName(), DescribeCurrent(), _currentColor, _currentChestArea.Rect);
            }
            else if (_nextChestArea.IsHovered)
            {
                _tooltip.Show(DescribeNextName(), DescribeNext(), _nextColor, _nextChestArea.Rect);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        private void RefreshByDice(int totalDiceCount)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_currentChestArea.IsHovered)
            {
                _tooltip.ReplaceText(DescribeCurrentName(), DescribeCurrent());
            }
            else if (_nextChestArea.IsHovered)
            {
                _tooltip.ReplaceText(DescribeNextName(), DescribeNext());
            }
        }

        private string DescribeCurrentName()
        {
            return CurrentName + FormatMultiplierAt(_state.TotalDiceCount);
        }

        private string DescribeCurrent()
        {
            int reachedDiceCount = NextDiceCount - _milestone.Interval;
            return reachedDiceCount > 0
                ? $"주사위 {reachedDiceCount}개를 모아서 받은 배수\n굴려서 얻는 골드에 곱해진다"
                : $"주사위 {_milestone.Interval}개를 모으면\n첫 상자가 열린다";
        }

        private string DescribeNextName()
        {
            return NextDiceCount > _maxDiceCount ? LastName : NextName + FormatMultiplierAt(NextDiceCount);
        }

        private string DescribeNext()
        {
            int nextDiceCount = NextDiceCount;
            return nextDiceCount > _maxDiceCount
                ? LastDescription
                : $"주사위 {nextDiceCount}개를 모으면 열린다\n앞으로 {nextDiceCount - _state.TotalDiceCount}개";
        }

        private string FormatMultiplierAt(int diceCount)
        {
            double itemBonus = _itemModifierSource.CalculateModifiers().MilestoneBonus;
            return NumberFormatter.FormatMultiplier(EconomyCalculator.CalculateMilestoneMultiplier(diceCount, _milestone, itemBonus));
        }
    }
}
