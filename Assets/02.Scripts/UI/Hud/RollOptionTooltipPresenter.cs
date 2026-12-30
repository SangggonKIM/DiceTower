using System.Globalization;
using Game.Common;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // AUTO·SPEED 버튼에 마우스를 올리면 하는 일과 지금 상태를 보인다. 올려 둔 채 상태가 바뀌면 글도 따라 바뀐다.
    public sealed class RollOptionTooltipPresenter : ViewBase
    {
        private const string SecondsPattern = "0.#";
        private const string AutoRollName = "AUTO (A키)";
        private const string SpeedName = "SPEED (S키)";

        [SerializeField] private HoverArea _autoRollArea;
        [SerializeField] private HoverArea _speedArea;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _lightColor = Color.white;

        private IAutoRollToggle _autoRollToggle;
        private GameSpeedCycle _gameSpeedCycle;

        public void Construct(IAutoRollToggle autoRollToggle, GameSpeedCycle gameSpeedCycle)
        {
            _autoRollToggle = autoRollToggle;
            _gameSpeedCycle = gameSpeedCycle;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _autoRollArea.OnHoverChanged += ShowOrHideAutoRoll;
            _speedArea.OnHoverChanged += ShowOrHideSpeed;
            _autoRollToggle.OnAutoRollChanged += RefreshAutoRoll;
            _gameSpeedCycle.OnSpeedChanged += RefreshSpeed;
        }

        protected override void Unsubscribe()
        {
            _autoRollArea.OnHoverChanged -= ShowOrHideAutoRoll;
            _speedArea.OnHoverChanged -= ShowOrHideSpeed;
            _autoRollToggle.OnAutoRollChanged -= RefreshAutoRoll;
            _gameSpeedCycle.OnSpeedChanged -= RefreshSpeed;
            _tooltip.Hide();
        }

        private void ShowOrHideAutoRoll()
        {
            ShowOrHide(_autoRollArea, AutoRollName, DescribeAutoRoll());
        }

        private void ShowOrHideSpeed()
        {
            ShowOrHide(_speedArea, SpeedName, DescribeSpeed());
        }

        private void ShowOrHide(HoverArea area, string shownName, string description)
        {
            if (area.IsHovered)
            {
                _tooltip.Show(shownName, description, _lightColor, area.Rect);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        private void RefreshAutoRoll()
        {
            if (_autoRollArea.IsHovered)
            {
                _tooltip.ReplaceText(AutoRollName, DescribeAutoRoll());
            }
        }

        private void RefreshSpeed()
        {
            if (_speedArea.IsHovered)
            {
                _tooltip.ReplaceText(SpeedName, DescribeSpeed());
            }
        }

        private string DescribeAutoRoll()
        {
            if (!_autoRollToggle.IsUnlocked)
            {
                return "주사위를 자동으로 굴린다\nAUTO ROLL 강화를 사면 열린다";
            }

            string seconds = _autoRollToggle.IntervalSeconds.ToString(SecondsPattern, CultureInfo.InvariantCulture);
            string nextState = _autoRollToggle.IsEnabled ? "켜짐, 누르면 끈다" : "꺼짐, 누르면 켠다";
            return $"{seconds}초마다 자동으로 굴린다\n지금 {nextState}";
        }

        private string DescribeSpeed()
        {
            string currentSpeed = GameSpeedToggleView.FormatSpeed(_gameSpeedCycle.CurrentSpeed);
            string nextSpeed = GameSpeedToggleView.FormatSpeed(_gameSpeedCycle.NextSpeed);
            return $"게임이 흐르는 빠르기를 바꾼다\n지금 {currentSpeed}, 누르면 {nextSpeed}";
        }
    }
}
