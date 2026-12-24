using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // PIP+: 가운데 눈이 위에서 떨어져 주사위에 콕 박힌다.
    public sealed class DiePipPropView : UpgradePropView
    {
        [SerializeField] private RectTransform _die;
        [SerializeField] private RectTransform _centerPip;
        [SerializeField] private float _startHeight = 26f;
        [SerializeField, Min(1f)] private float _startScale = 2.4f;
        [SerializeField, Min(0.01f)] private float _dropSeconds = 0.1f;
        [SerializeField, Range(0.5f, 1f)] private float _pressedHeight = 0.84f;
        [SerializeField, Min(0.01f)] private float _reboundSeconds = 0.17f;

        protected override Sequence CreateReaction()
        {
            return DOTween.Sequence()
                .Append(ValueTween.Create(1f, 0f, _dropSeconds, LiftPip).SetEase(Ease.InQuad))
                .AppendCallback(() => _die.localScale = new Vector3(2f - _pressedHeight, _pressedHeight, 1f))
                .Append(_die.DOScale(Vector3.one, _reboundSeconds).SetEase(Ease.OutBack));
        }

        protected override void ReturnToRest()
        {
            LiftPip(0f);
            _die.localScale = Vector3.one;
        }

        private void LiftPip(float ratio)
        {
            _centerPip.anchoredPosition = new Vector2(_centerPip.anchoredPosition.x, _startHeight * ratio);
            _centerPip.localScale = Vector3.one * Mathf.Lerp(1f, _startScale, ratio);
        }
    }
}
