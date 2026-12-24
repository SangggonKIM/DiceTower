using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    public static class ScalePulse
    {
        private const float RiseRatio = 0.35f;
        private const float BounceRiseRatio = 0.15f;
        private const float BounceAmplitude = 1f;
        private const float BouncePeriod = 0.35f;

        // restScale → restScale × peakRatio → restScale
        public static Sequence Play(Transform target, float restScale, float peakRatio, float seconds)
        {
            float riseSeconds = seconds * RiseRatio;
            return DOTween.Sequence()
                .Append(target.DOScale(restScale * peakRatio, riseSeconds).SetEase(Ease.OutQuad))
                .Append(target.DOScale(restScale, seconds - riseSeconds).SetEase(Ease.InOutQuad));
        }

        // 확 커졌다가 restScale을 지나쳐 몇 번 출렁이며 멈춘다.
        public static Sequence PlayBounce(Transform target, float restScale, float peakRatio, float seconds)
        {
            float riseSeconds = seconds * BounceRiseRatio;
            return DOTween.Sequence()
                .Append(target.DOScale(restScale * peakRatio, riseSeconds).SetEase(Ease.OutQuad))
                .Append(target.DOScale(restScale, seconds - riseSeconds).SetEase(Ease.OutElastic, BounceAmplitude, BouncePeriod));
        }
    }
}
