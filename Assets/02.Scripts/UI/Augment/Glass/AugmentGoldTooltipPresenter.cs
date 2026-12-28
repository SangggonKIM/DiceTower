using Game.Common;
using Game.Core;
using Game.Outgame.Augment;
using UnityEngine;

namespace Game.UI
{
    // 술잔에 마우스를 올리면 지금까지 번 골드와 다음 증강에 필요한 골드를 보인다.
    public sealed class AugmentGoldTooltipPresenter : ViewBase
    {
        private const string Title = "다음 증강";
        private const string EarnedPrefix = "지금까지 번 골드 ";
        private const string NextPrefix = "\n필요한 골드 ";

        [SerializeField] private HoverArea _glassArea;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _lightColor = Color.yellow;

        private AugmentManager _augmentManager;

        public void Construct(AugmentManager augmentManager)
        {
            _augmentManager = augmentManager;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _glassArea.OnHoverChanged += PopUpHovered;
            _augmentManager.OnProgressChanged += Refresh;
            PopUpHovered();
        }

        protected override void Unsubscribe()
        {
            _glassArea.OnHoverChanged -= PopUpHovered;
            _augmentManager.OnProgressChanged -= Refresh;
            _tooltip.Hide();
        }

        private void PopUpHovered()
        {
            if (_glassArea.IsHovered)
            {
                _tooltip.Show(Title, DescribeGold(), _lightColor, _glassArea.Rect);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        private void Refresh()
        {
            if (_glassArea.IsHovered)
            {
                _tooltip.ReplaceText(Title, DescribeGold());
            }
        }

        private string DescribeGold()
        {
            AugmentProgress progress = _augmentManager.CalculateProgress();
            return EarnedPrefix + NumberFormatter.Format(progress.EarnedGold) + NextPrefix + NumberFormatter.Format(progress.NextThreshold);
        }
    }
}
