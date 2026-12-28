using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 뽑기 틀 바닥의 보물 상자. 쿵 떨어지고, 덜컹거리다, 뚜껑이 터지며 열린다.
    public sealed class LootChestView : MonoBehaviour
    {
        private const float SquashSeconds = 0.12f;
        private const float PopSeconds = 0.08f;
        private const float OpenBounceSeconds = 0.35f;
        private const float LeaveSeconds = 0.16f;

        [SerializeField] private Image _chest;
        [SerializeField] private Image _glow;
        [SerializeField] private Sprite _closedFrame;
        [SerializeField] private Sprite _leakingFrame;
        [SerializeField] private Sprite _poppingFrame;
        [SerializeField] private Sprite[] _openFrames;
        [SerializeField, Min(0.02f)] private float _openFrameSeconds = 0.16f;
        [SerializeField] private float _dropHeight = 700f;
        [SerializeField] private float _rattleDegrees = 9f;
        [SerializeField, Min(1f)] private float _rattleSwings = 7f;
        [SerializeField, Min(1f)] private float _burstScale = 1.45f;

        private bool _isOpen;

        private RectTransform Body
        {
            get { return (RectTransform)transform; }
        }

        public Tween CreateDropTween(float seconds)
        {
            return ValueTween.Create(_dropHeight, 0f, seconds, height => Body.anchoredPosition = new Vector2(Body.anchoredPosition.x, height))
                .SetEase(Ease.InQuad);
        }

        public Tween CreateSquashTween()
        {
            return DOTween.Sequence()
                .Append(Body.DOScale(new Vector3(1.25f, 0.7f, 1f), SquashSeconds * 0.35f))
                .Append(Body.DOScale(Vector3.one, SquashSeconds * 0.65f).SetEase(Ease.OutBack));
        }

        // 터질 때가 가까울수록 크게 흔들리고 틈으로 빛이 샌다.
        public Tween CreateRattleTween(float seconds)
        {
            return ValueTween.Create(0f, 1f, seconds, progress =>
            {
                _chest.sprite = progress > 0.4f ? _leakingFrame : _closedFrame;
                float swing = Mathf.Sin(progress * _rattleSwings * Mathf.PI * 2f) * _rattleDegrees * Mathf.Lerp(0.4f, 1f, progress);
                Body.localRotation = Quaternion.Euler(0f, 0f, progress < 1f ? swing : 0f);
            });
        }

        public Tween CreateBurstTween()
        {
            return DOTween.Sequence()
                .AppendCallback(PopLid)
                .Append(Body.DOScale(_burstScale, PopSeconds).SetEase(Ease.OutQuad))
                .AppendCallback(ShowOpen)
                .Append(Body.DOScale(1f, OpenBounceSeconds).SetEase(Ease.OutBack));
        }

        public void ShowClosed()
        {
            _isOpen = false;
            _glow.enabled = false;
            _chest.sprite = _closedFrame;
            PlaceUpright();
        }

        public void ShowOpen()
        {
            _isOpen = true;
            _glow.enabled = true;
            _chest.sprite = _openFrames[0];
            Body.localRotation = Quaternion.identity;
        }

        public void SettleOpen()
        {
            ShowOpen();
            PlaceUpright();
        }

        public Tween CreateLeaveTween()
        {
            return Body.DOScale(0f, LeaveSeconds).SetEase(Ease.InBack);
        }

        private void PopLid()
        {
            _glow.enabled = true;
            _chest.sprite = _poppingFrame;
            Body.localRotation = Quaternion.identity;
        }

        private void PlaceUpright()
        {
            Body.localScale = Vector3.one;
            Body.localRotation = Quaternion.identity;
            Body.anchoredPosition = new Vector2(Body.anchoredPosition.x, 0f);
        }

        private void Update()
        {
            if (_isOpen)
            {
                _chest.sprite = _openFrames[(int)(Time.unscaledTime / _openFrameSeconds) % _openFrames.Length];
            }
        }
    }
}
