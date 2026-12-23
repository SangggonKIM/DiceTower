using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    public static class ScalePulse
    {
        private const float RiseRatio = 0.35f;

        // restScale → restScale × peakRatio → restScale
        public static Sequence Play(Transform target, float restScale, float peakRatio, float seconds)
        {
            float riseSeconds = seconds * RiseRatio;
            return DOTween.Sequence()
                .Append(target.DOScale(restScale * peakRatio, riseSeconds).SetEase(Ease.OutQuad))
                .Append(target.DOScale(restScale, seconds - riseSeconds).SetEase(Ease.InOutQuad));
        }
    }
}
