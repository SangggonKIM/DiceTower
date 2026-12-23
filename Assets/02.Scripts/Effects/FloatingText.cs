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

        private Tween _riseTween;
        private Tween _fadeTween;

        public void Play(string text, Color color, Vector2 worldPosition, Action<FloatingText> onFinished)
        {
            _text.text = text;
            _text.color = color;
            _text.alpha = OpaqueAlpha;
            transform.position = worldPosition;

            _riseTween = transform.DOMoveY(worldPosition.y + _riseDistance, _durationSeconds).SetEase(Ease.OutQuad);
            _fadeTween = DOTween.To(() => _text.alpha, alpha => _text.alpha = alpha, TransparentAlpha, _durationSeconds)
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
        }
    }
}
