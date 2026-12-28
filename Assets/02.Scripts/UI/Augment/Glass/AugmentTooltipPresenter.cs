using Game.Core;
using Game.Data;
using Game.Outgame.Augment;
using UnityEngine;

namespace Game.UI
{
    // 술잔의 증강에 마우스를 올리면 효과, 고른 횟수, 그만큼 쌓인 지금 효과를 보인다.
    public sealed class AugmentTooltipPresenter : MonoBehaviour
    {
        private const string PickedPrefix = "\n고른 횟수 ";
        private const string PickedSuffix = "번";
        private const string EffectPrefix = "\n지금 효과 ";
        private const string MultiplierPrefix = "x";
        private const string PointsPrefix = "+";
        private const string PointsSuffix = "점";

        [SerializeField] private PointedTooltipView _tooltip;

        private AugmentManager _augmentManager;
        private AugmentIceView _hoveredIce;

        public void Bind(AugmentManager augmentManager)
        {
            _augmentManager = augmentManager;
            _tooltip.Hide();
        }

        public void Show(AugmentIceView ice, bool isHovered)
        {
            if (isHovered)
            {
                _hoveredIce = ice;
                _tooltip.Show(ice.Augment.Name, Describe(ice.Augment), ice.LightColor, (RectTransform)ice.transform);
            }
            else if (_hoveredIce == ice)
            {
                _hoveredIce = null;
                _tooltip.Hide();
            }
        }

        public void Refresh()
        {
            if (_hoveredIce != null)
            {
                _tooltip.ReplaceText(_hoveredIce.Augment.Name, Describe(_hoveredIce.Augment));
            }
        }

        private string Describe(AugmentRow augment)
        {
            string picked = PickedPrefix + _augmentManager.CountStacks(augment.Id) + PickedSuffix;
            return augment.Description + picked + EffectPrefix + FormatEffect(augment);
        }

        private string FormatEffect(AugmentRow augment)
        {
            string amount = NumberFormatter.FormatMultiplier(_augmentManager.CalculateStackedValue(augment));
            return augment.Effect == AugmentEffects.LuckySix ? PointsPrefix + amount + PointsSuffix : MultiplierPrefix + amount;
        }
    }
}
