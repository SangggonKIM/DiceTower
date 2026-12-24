using System;
using DG.Tweening;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 증강 칸 하나. 증강마다 자리가 정해져 있고, 아직 없는 증강은 어둡게 보인다.
    public sealed class AugmentSlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float RestScale = 1f;

        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private Image _frameImage;
        [SerializeField] private TMP_Text _effectText;
        [SerializeField] private Color _ownedFrameColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color _missingFrameColor = new Color(1f, 1f, 1f, 0.25f);
        [SerializeField] private Color _missingIconColor = new Color(0.3f, 0.36f, 0.42f, 0.7f);
        [SerializeField, Min(1f)] private float _popPeakScale = 1.35f;
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.6f;

        private Action<AugmentRow, bool> _slotHovered;

        public AugmentRow Augment { get; private set; }

        public void Bind(AugmentRow augment, Sprite icon, Action<AugmentRow, bool> slotHovered)
        {
            Augment = augment;
            _iconImage.sprite = icon;
            _slotHovered = slotHovered;
        }

        public void RenderOwned(string effectLabel)
        {
            _iconImage.color = Color.white;
            _livingIcon.Wake(_iconImage.sprite);
            _frameImage.color = _ownedFrameColor;
            _effectText.text = effectLabel;
        }

        public void RenderMissing()
        {
            _iconImage.color = _missingIconColor;
            _livingIcon.Sleep();
            _frameImage.color = _missingFrameColor;
            _effectText.text = string.Empty;
        }

        public void Pop()
        {
            _livingIcon.Flare();
            transform.DOKill();
            ScalePulse.PlayBounce(transform, RestScale, _popPeakScale, _popSeconds).SetTarget(transform).SetUpdate(true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _livingIcon.Flare();
            _slotHovered(Augment, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _slotHovered(Augment, false);
        }

        private void OnDisable()
        {
            transform.DOKill();
            transform.localScale = Vector3.one * RestScale;
        }
    }
}
