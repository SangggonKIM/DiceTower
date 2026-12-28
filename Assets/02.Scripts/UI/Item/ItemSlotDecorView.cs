using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 오른쪽 패널 아이템 칸의 치장: 빈 칸과 찬 칸의 틀, 뒤에서 숨 쉬는 불빛, 숫자판, 새 아이템이 꽂히는 순간과 발동 순간의 번쩍임.
    public sealed class ItemSlotDecorView : MonoBehaviour
    {
        private const float BounceRatio = 0.7f;

        [SerializeField] private Image _frame;
        [SerializeField] private Sprite _emptyFrame;
        [SerializeField] private Sprite _filledFrame;
        [SerializeField] private RectTransform _icon;
        [SerializeField] private Image _halo;
        [SerializeField] private GleamSweepView _gleam;
        [SerializeField] private Image _counterPlate;
        [SerializeField] private Image _progressBack;
        [SerializeField, Range(0f, 1f)] private float _dimmestHaloAlpha = 0.08f;
        [SerializeField, Range(0f, 1f)] private float _brightestHaloAlpha = 0.34f;
        [SerializeField, Min(0.1f)] private float _breathSeconds = 2.2f;
        [SerializeField, Min(1f)] private float _seatStartScale = 2.4f;
        [SerializeField, Min(0.01f)] private float _seatSeconds = 0.16f;
        [SerializeField, Min(1f)] private float _seatPeakScale = 1.3f;
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.55f;

        private bool _isFilled;
        private float _flash;
        private Tween _flashing;
        private Sequence _seating;

        public void ShowFilled(bool isFilled)
        {
            _isFilled = isFilled;
            _frame.sprite = isFilled ? _filledFrame : _emptyFrame;
            _gleam.gameObject.SetActive(isFilled);
        }

        public void ShowCounterPlate(bool isVisible)
        {
            _counterPlate.enabled = isVisible;
        }

        public void ShowProgressBack(bool isVisible)
        {
            _progressBack.enabled = isVisible;
        }

        // 크게 나타난 아이콘이 칸에 쾅 꽂히고 출렁인다.
        public void PlaySeat()
        {
            _seating?.Kill();
            _icon.localScale = Vector3.one * _seatStartScale;
            _seating = DOTween.Sequence()
                .SetUpdate(true)
                .Append(_icon.DOScale(1f, _seatSeconds).SetEase(Ease.InQuad))
                .AppendCallback(Flash)
                .Append(ScalePulse.PlayBounce(_icon, 1f, _seatPeakScale, _flashSeconds * BounceRatio));
        }

        public void Flash()
        {
            _gleam.Sweep();
            _flashing?.Kill();
            _flashing = ValueTween.Create(1f, 0f, _flashSeconds, flash => _flash = flash).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        private void Update()
        {
            float breath = (Mathf.Sin((Time.unscaledTime / _breathSeconds * Mathf.PI * 2f) - transform.GetSiblingIndex()) + 1f) * 0.5f;
            float restingAlpha = _isFilled ? Mathf.Lerp(_dimmestHaloAlpha, _brightestHaloAlpha, breath) : 0f;
            Color color = _halo.color;
            color.a = Mathf.Max(restingAlpha, _flash);
            _halo.color = color;
        }

        private void OnDisable()
        {
            _flashing?.Kill();
            _seating?.Kill();
            _flash = 0f;
            _icon.localScale = Vector3.one;
        }
    }
}
