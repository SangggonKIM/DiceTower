using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // LUCK: 클로버가 한 바퀴 돌고 둘레에서 빛이 튄다.
    public sealed class CloverPropView : UpgradePropView
    {
        [SerializeField] private RectTransform _clover;
        [SerializeField] private Image[] _sparkles;
        [SerializeField] private float _spinDegrees = -360f;
        [SerializeField, Min(0.01f)] private float _spinSeconds = 0.27f;
        [SerializeField, Min(1f)] private float _peakScale = 1.18f;
        [SerializeField, Min(1f)] private float _sparkleScale = 2.2f;

        protected override Sequence CreateReaction()
        {
            foreach (Image sparkle in _sparkles)
            {
                sparkle.enabled = true;
            }

            return DOTween.Sequence()
                .Append(ValueTween.Create(0f, _spinDegrees, _spinSeconds, Turn).SetEase(Ease.OutQuad))
                .Join(ScalePulse.Play(_clover, 1f, _peakScale, _spinSeconds))
                .Join(ValueTween.Create(_sparkleScale, 0f, _spinSeconds, ScaleSparkles).SetEase(Ease.InQuad))
                .AppendCallback(HideSparkles);
        }

        protected override void ReturnToRest()
        {
            Turn(0f);
            _clover.localScale = Vector3.one;
            HideSparkles();
        }

        private void Turn(float degrees)
        {
            _clover.localRotation = Quaternion.Euler(0f, 0f, degrees);
        }

        private void ScaleSparkles(float scale)
        {
            foreach (Image sparkle in _sparkles)
            {
                sparkle.rectTransform.localScale = Vector3.one * scale;
            }
        }

        private void HideSparkles()
        {
            foreach (Image sparkle in _sparkles)
            {
                sparkle.enabled = false;
            }
        }
    }
}
