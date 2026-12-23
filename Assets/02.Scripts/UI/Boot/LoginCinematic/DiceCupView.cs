using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class DiceCupView : MonoBehaviour
    {
        [SerializeField] private RectTransform _cup;
        [SerializeField] private RectTransform _lid;
        [SerializeField] private Image _lidImage;
        [SerializeField] private OneShotFlipbookView[] _closePuffs;
        [SerializeField] private float _lidTravel = 1100f;
        [SerializeField] private float _closeSeconds = 0.38f;
        [SerializeField] private float _openSeconds = 0.5f;
        [SerializeField] private float _pressDepth = 9f;
        [SerializeField] private float _pressSeconds = 0.14f;
        [SerializeField] private float _shakeSeconds = 0.75f;
        [SerializeField] private float _shakeSwings = 3.5f;
        [SerializeField] private float _shakeWidth = 54f;
        [SerializeField] private float _shakeHop = 27f;
        [SerializeField] private float _lidRattle = 6f;

        private Vector2 _cupRestPosition;
        private Vector2 _lidRestPosition;

        private void Awake()
        {
            _cupRestPosition = _cup.anchoredPosition;
            _lidRestPosition = _lid.anchoredPosition;
            _lidImage.enabled = false;
        }

        public Sequence CreateCloseSequence()
        {
            Sequence sequence = DOTween.Sequence();
            sequence.AppendCallback(() => _lidImage.enabled = true);
            sequence.Append(ValueTween.Create(_lidTravel, 0f, _closeSeconds, LiftLid).SetEase(Ease.InQuad));
            foreach (OneShotFlipbookView puff in _closePuffs)
            {
                sequence.Insert(_closeSeconds, puff.CreatePlayTween());
            }

            sequence.Insert(_closeSeconds, ValueTween.Create(0f, 1f, _pressSeconds, PressCup));
            return sequence;
        }

        public Tween CreateShakeTween()
        {
            return ValueTween.Create(0f, 1f, _shakeSeconds, Shake);
        }

        public Sequence CreateOpenSequence()
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(ValueTween.Create(0f, 1f, _pressSeconds, PressCup));
            sequence.Append(ValueTween.Create(0f, _lidTravel, _openSeconds, LiftLid).SetEase(Ease.InCubic));
            sequence.AppendCallback(() => _lidImage.enabled = false);
            return sequence;
        }

        private void LiftLid(float height)
        {
            _lid.anchoredPosition = PixelGrid.Snap(_lidRestPosition + Vector2.up * height);
        }

        private void PressCup(float progress)
        {
            _cup.anchoredPosition = PixelGrid.Snap(_cupRestPosition + Vector2.down * (_pressDepth * Mathf.Sin(progress * Mathf.PI)));
        }

        private void Shake(float progress)
        {
            float swing = progress * _shakeSwings * Mathf.PI * 2f;
            float strength = Mathf.Sin(progress * Mathf.PI);
            var offset = new Vector2(Mathf.Sin(swing) * _shakeWidth, Mathf.Abs(Mathf.Cos(swing)) * _shakeHop);
            _cup.anchoredPosition = PixelGrid.Snap(_cupRestPosition + offset * strength);
            LiftLid(Mathf.Abs(Mathf.Sin(swing)) * _lidRattle * strength);
        }
    }
}
