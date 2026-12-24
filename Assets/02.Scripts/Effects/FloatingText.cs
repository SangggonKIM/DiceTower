using System;
using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;

namespace Game.Effects
{
    // 월드 공간에서 떠오르며 사라지는 글자 하나. FloatingTextSpawner가 풀에서 꺼내 쓴다.
    public sealed class FloatingText : MonoBehaviour, IPoolable
    {
        private const float TransparentAlpha = 0f;
        private const float OpaqueAlpha = 1f;

        [SerializeField] private TextMeshPro _text;
        [SerializeField] private float _riseDistance = 0.6f;
        [SerializeField] private float _durationSeconds = 0.7f;
        [Tooltip("이 비율만큼은 또렷하게 보이고 그 뒤에 흐려진다.")]
        [SerializeField, Range(0f, 0.9f)] private float _opaqueRatio = 0.45f;
        [Tooltip("나올 때 이 배율에서 원래 크기로 줄어들며 튄다.")]
        [SerializeField, Min(1f)] private float _popPeakRatio = 1.7f;
        [SerializeField, Min(0f)] private float _popSeconds = 0.14f;

        private Tween _riseTween;
        private Tween _fadeTween;
        private Tween _popTween;

        public void Play(string text, Color color, Vector2 worldPosition, float scale, Action<FloatingText> onFinished)
        {
            _text.text = text;
            _text.color = color;
            _text.alpha = OpaqueAlpha;
            transform.position = worldPosition;
            transform.localScale = Vector3.one * (scale * _popPeakRatio);

            _riseTween = transform.DOMoveY(worldPosition.y + _riseDistance, _durationSeconds).SetEase(Ease.OutQuad);
            _popTween = transform.DOScale(scale, _popSeconds).SetEase(Ease.OutQuad);
            float opaqueSeconds = _durationSeconds * _opaqueRatio;
            _fadeTween = DOTween.To(() => _text.alpha, alpha => _text.alpha = alpha, TransparentAlpha, _durationSeconds - opaqueSeconds)
                .SetDelay(opaqueSeconds)
                .SetEase(Ease.InQuad)
                .OnComplete(() => onFinished(this));
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _riseTween?.Kill();
            _fadeTween?.Kill();
            _popTween?.Kill();
        }
    }
}
