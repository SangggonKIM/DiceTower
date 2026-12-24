using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도미노 한 장. 튀어 오르며 좌우로 기우뚱거리다 제자리에 선다.
    [Serializable]
    public sealed class ShakingDomino
    {
        private const float PunchElasticity = 0.6f;

        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _face;
        [Tooltip("도미노와 같은 모양으로 덮는 하얀 번쩍임.")]
        [SerializeField] private Image _flash;

        private Vector2 _restPosition;

        public void RememberRest()
        {
            _restPosition = _body.anchoredPosition;
            StandStill();
        }

        public Sequence CreateShake(QuantityRaiseTier tier, float direction)
        {
            var tilt = new Vector3(0f, 0f, tier.TiltDegrees * direction);
            return DOTween.Sequence()
                .Join(_body.DOPunchRotation(tilt, tier.ShakeSeconds, tier.Swings, PunchElasticity))
                .Join(_body.DOPunchAnchorPos(Vector2.up * tier.HopHeight, tier.ShakeSeconds, tier.Swings, 0f))
                .Join(ScalePulse.PlayBounce(_body, 1f, tier.PeakScale, tier.ShakeSeconds))
                .Join(ValueTween.Create(tier.FlashAlpha, 0f, tier.ShakeSeconds, ShowFlash).SetEase(Ease.OutQuad));
        }

        public void StandStill()
        {
            _body.anchoredPosition = _restPosition;
            _body.localRotation = Quaternion.identity;
            _body.localScale = Vector3.one;
            ShowFlash(0f);
        }

        private void ShowFlash(float alpha)
        {
            _flash.enabled = alpha > 0f;
            _flash.sprite = _face.sprite;
            Color color = _flash.color;
            color.a = alpha;
            _flash.color = color;
        }
    }
}
