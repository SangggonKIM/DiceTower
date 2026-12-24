using Game.Core;
using Game.Data;
using Game.Outgame.Augment;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 마우스를 올린 증강의 이름, 설명, 보유 개수와 지금 효과 크기.
    public sealed class AugmentTooltipView : MonoBehaviour
    {
        private const string MultiplierPrefix = "x";
        private const string PointsPrefix = "+";
        private const string OwnedPrefix = "보유 ";
        private const string OwnedSuffix = "개, 지금 효과 ";

        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _text;

        private AugmentManager _augmentManager;
        private AugmentRow _shownAugment;

        public void Bind(AugmentManager augmentManager)
        {
            _augmentManager = augmentManager;
            Refresh();
        }

        public void Show(AugmentRow augment, bool isHovered)
        {
            _shownAugment = isHovered ? augment : null;
            Refresh();
        }

        public void Refresh()
        {
            _root.SetActive(_shownAugment != null);
            if (_shownAugment == null)
            {
                return;
            }

            string prefix = _shownAugment.Effect == AugmentEffects.LuckySix ? PointsPrefix : MultiplierPrefix;
            string effect = prefix + NumberFormatter.FormatMultiplier(_augmentManager.CalculateStackedValue(_shownAugment));
            string ownedLine = OwnedPrefix + _augmentManager.CountStacks(_shownAugment.Id) + OwnedSuffix + effect;
            _text.text = _shownAugment.Name + "\n" + _shownAugment.Description + "\n" + ownedLine;
        }
    }
}
