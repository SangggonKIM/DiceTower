using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 슬롯머신 전체의 손맛: 누르는 동안 움츠러들어 덜덜 떨고, 놓으면 등급만큼 튀어 오르고, 릴이 다 멈추면 번쩍이며 코인을 뿜는다.
    public sealed class SlotMachineFeel : MonoBehaviour
    {
        private const float PunchElasticity = 0.6f;

        [SerializeField] private RectTransform _machine;
        [Tooltip("기계와 같은 모양으로 덮는 하얀 번쩍임.")]
        [SerializeField] private Image _flash;
        [SerializeField] private Image _halo;
        [SerializeField] private PieceBurstView _coinBurst;

        [Header("누르는 동안")]
        [SerializeField, Range(0.5f, 1f)] private float _squeezedScale = 0.88f;
        [SerializeField, Min(0.01f)] private float _squeezeSeconds = 0.1f;
        [Tooltip("게이지가 가득일 때 좌우로 떠는 폭(기준 해상도 px).")]
        [SerializeField, Min(0f)] private float _rumblePixels = 4f;
        [SerializeField, Min(0f)] private float _rumblesPerSecond = 15f;

        [Header("릴이 다 멈췄을 때")]
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.25f;

        private Tween _popping;
        private Tween _celebrating;

        private void OnDisable()
        {
            StopMoving();
            StopCelebrating();
        }

        public void Squeeze()
        {
            StopMoving();
            StopCelebrating();
            _popping = _machine.DOScale(_squeezedScale, _squeezeSeconds).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        public void Rumble(float intensity)
        {
            float swing = Mathf.Sin(Time.unscaledTime * _rumblesPerSecond * Mathf.PI * 2f);
            _machine.anchoredPosition = Vector2.right * (swing * _rumblePixels * intensity);
        }

        public void Pop(SlotGradeTier tier)
        {
            _popping?.Kill();
            _machine.localRotation = Quaternion.identity;
            _machine.anchoredPosition = Vector2.zero;
            _popping = DOTween.Sequence().SetUpdate(true)
                .Join(ScalePulse.PlayBounce(_machine, 1f, tier.PeakScale, tier.PopSeconds))
                .Join(_machine.DOPunchRotation(Vector3.forward * tier.TiltDegrees, tier.PopSeconds, tier.Swings, PunchElasticity))
                .Join(_machine.DOPunchAnchorPos(Vector2.up * tier.HopHeight, tier.PopSeconds, tier.Swings, 0f));
        }

        public void Celebrate(SlotGradeTier tier)
        {
            StopCelebrating();
            _halo.color = tier.Color;
            _celebrating = DOTween.Sequence().SetUpdate(true)
                .Join(ValueTween.Create(tier.FlashAlpha, 0f, _flashSeconds, alpha => ShowAlpha(_flash, alpha)).SetEase(Ease.OutQuad))
                .Join(ValueTween.Create(tier.HaloAlpha, 0f, tier.HoldSeconds, alpha => ShowAlpha(_halo, alpha)).SetEase(Ease.InQuad));
            _coinBurst.Burst(Mathf.Min(tier.CoinCount, _coinBurst.PieceCapacity), tier.CoinDistance);
        }

        private void StopMoving()
        {
            _popping?.Kill();
            _machine.localScale = Vector3.one;
            _machine.localRotation = Quaternion.identity;
            _machine.anchoredPosition = Vector2.zero;
        }

        private void StopCelebrating()
        {
            _celebrating?.Kill();
            ShowAlpha(_flash, 0f);
            ShowAlpha(_halo, 0f);
        }

        private static void ShowAlpha(Image image, float alpha)
        {
            image.enabled = alpha > 0f;
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}
