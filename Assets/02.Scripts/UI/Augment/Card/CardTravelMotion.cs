using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 카드가 자리를 오가는 움직임: 뒷면으로 날아와 뒤집히기, 받은 자리로 날아가기, 작아져 사라지기.
    // 제자리에서의 자세는 CardPoseMotion이 맡아서, 서로 다른 Transform을 움직인다.
    public sealed class CardTravelMotion : MonoBehaviour
    {
        private const float EdgeOnDegrees = 90f;

        [SerializeField] private AugmentCardFeelData _feel;
        [Tooltip("카드 자리와 카드 그림 사이의 빈 부모.")]
        [SerializeField] private RectTransform _flight;
        [SerializeField] private CardPoseMotion _pose;
        [SerializeField] private CardFaceLight _light;

        // revealFront는 카드가 옆으로 서서 앞뒤가 보이지 않는 순간에 부른다.
        public Sequence CreateDeal(Vector3 deckPosition, Action revealFront)
        {
            float halfFlip = _feel.DealFlipSeconds * 0.5f;
            _flight.localPosition = LocalPointOf(deckPosition);
            _flight.localRotation = Quaternion.Euler(0f, 0f, _feel.DealSpinDegrees);
            _flight.localScale = Vector3.one * _feel.DealStartScale;
            return DOTween.Sequence()
                .Append(_flight.DOLocalMove(Vector3.zero, _feel.DealFlySeconds).SetEase(Ease.OutCubic))
                .Join(_flight.DOLocalRotate(Vector3.zero, _feel.DealFlySeconds).SetEase(Ease.OutCubic))
                .Join(_flight.DOScale(1f, _feel.DealFlySeconds).SetEase(Ease.InQuad))
                .Append(ValueTween.Create(0f, EdgeOnDegrees, halfFlip, Turn).SetEase(Ease.InSine))
                .AppendCallback(() => revealFront())
                .Append(ValueTween.Create(-EdgeOnDegrees, 0f, halfFlip, Turn).SetEase(Ease.OutSine));
        }

        public Sequence CreateClaim(Vector3 ownedPosition)
        {
            return DOTween.Sequence()
                .Append(_flight.DOScale(_feel.ClaimGrowScale, _feel.ClaimGrowSeconds).SetEase(Ease.OutBack))
                .Join(_light.CreateFlash(_feel.ClaimGrowSeconds))
                .Append(_flight.DOLocalMove(LocalPointOf(ownedPosition), _feel.ClaimFlySeconds).SetEase(Ease.InCubic))
                .Join(_flight.DOScale(_feel.ClaimEndScale, _feel.ClaimFlySeconds).SetEase(Ease.InQuad))
                .Join(_flight.DOLocalRotate(new Vector3(0f, 0f, _feel.ClaimSpinDegrees), _feel.ClaimFlySeconds).SetEase(Ease.InQuad));
        }

        public Tween CreateDismiss()
        {
            return _flight.DOScale(0f, _feel.DismissSeconds).SetEase(Ease.InBack);
        }

        public void Settle()
        {
            _flight.localPosition = Vector3.zero;
            _flight.localRotation = Quaternion.identity;
            _flight.localScale = Vector3.one;
            Turn(0f);
        }

        private Vector3 LocalPointOf(Vector3 worldPosition)
        {
            Vector3 point = _flight.parent.InverseTransformPoint(worldPosition);
            point.z = 0f;
            return point;
        }

        private void Turn(float degrees)
        {
            _pose.TurnDegrees = degrees;
        }
    }
}
