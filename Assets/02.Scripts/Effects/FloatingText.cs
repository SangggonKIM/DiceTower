using System;
using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Effects
{
    // 월드 공간에서 떠오르며 사라지는 글자 하나. FloatingTextSpawner가 풀에서 꺼내 쓴다.
    public sealed class FloatingText : MonoBehaviour, IPoolable
    {
        private const float TransparentAlpha = 0f;
        private const float OpaqueAlpha = 1f;

        [SerializeField] private TextMeshPro _text;
        [Tooltip("글자 뒤에 깔리는 부드러운 빛. 글자색으로 물든다.")]
        [SerializeField] private SpriteRenderer _glow;
        [SerializeField, Range(0f, 1f)] private float _glowAlpha = 0.6f;
        [Tooltip("글자색보다 이만큼 어두운 빛이라야 흰 주사위 위에서 글자가 묻히지 않는다.")]
        [SerializeField, Range(0f, 1f)] private float _glowBrightness = 0.55f;
        [Tooltip("빛이 글자 밖으로 번지는 크기(월드 유닛, 1배 기준).")]
        [SerializeField] private Vector2 _glowMargin = new Vector2(0.2f, 0.22f);
        [SerializeField] private float _riseDistance = 0.6f;
        [SerializeField] private float _durationSeconds = 0.7f;
        [Tooltip("이 비율만큼은 또렷하게 보이고 그 뒤에 흐려진다.")]
        [SerializeField, Range(0f, 0.9f)] private float _opaqueRatio = 0.45f;
        [Tooltip("나올 때 이 배율에서 원래 크기보다 작아졌다가 돌아오며 튄다.")]
        [SerializeField, Min(1f)] private float _popPeakRatio = 1.9f;
        [SerializeField, Min(0f)] private float _popSeconds = 0.26f;
        [SerializeField, Min(0f)] private float _popOvershoot = 2.6f;
        [Tooltip("나올 때 좌우 아무 쪽으로 이만큼까지 기울었다가 바로 선다.")]
        [SerializeField, Range(0f, 45f)] private float _popTiltDegrees = 14f;
        [Tooltip("사라질 때 이 배율까지 작아진다.")]
        [SerializeField, Range(0f, 1f)] private float _vanishScale = 0.4f;

        private Tween _riseTween;
        private Tween _fadeTween;
        private Tween _popTween;
        private Tween _tiltTween;

        public void Play(string text, Color color, Vector2 worldPosition, float scale, Action<FloatingText> onFinished)
        {
            _text.text = text;
            _text.color = color;
            LightUp(color);
            RenderAlpha(OpaqueAlpha);
            transform.position = worldPosition;
            transform.localScale = Vector3.one * (scale * _popPeakRatio);
            transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-_popTiltDegrees, _popTiltDegrees));

            _riseTween = transform.DOMoveY(worldPosition.y + _riseDistance, _durationSeconds).SetEase(Ease.OutQuad);
            _popTween = transform.DOScale(scale, _popSeconds).SetEase(Ease.OutBack, _popOvershoot);
            _tiltTween = transform.DOLocalRotate(Vector3.zero, _popSeconds).SetEase(Ease.OutBack, _popOvershoot);
            float opaqueSeconds = _durationSeconds * _opaqueRatio;
            _fadeTween = DOTween.To(() => _text.alpha, alpha => Vanish(alpha, scale), TransparentAlpha, _durationSeconds - opaqueSeconds)
                .SetDelay(opaqueSeconds)
                .SetEase(Ease.InQuad)
                .OnComplete(() => onFinished(this));
        }

        private void LightUp(Color color)
        {
            _glow.color = Color.Lerp(Color.black, color, _glowBrightness);
            Vector2 textSize = _text.GetPreferredValues();
            Vector2 glowSpriteSize = _glow.sprite.bounds.size;
            _glow.transform.localScale = new Vector3((textSize.x + _glowMargin.x) / glowSpriteSize.x, (textSize.y + _glowMargin.y) / glowSpriteSize.y, 1f);
        }

        private void RenderAlpha(float alpha)
        {
            _text.alpha = alpha;
            Color glowColor = _glow.color;
            glowColor.a = alpha * _glowAlpha;
            _glow.color = glowColor;
        }

        private void Vanish(float alpha, float scale)
        {
            RenderAlpha(alpha);
            transform.localScale = Vector3.one * (scale * Mathf.Lerp(_vanishScale, 1f, alpha));
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _riseTween?.Kill();
            _fadeTween?.Kill();
            _popTween?.Kill();
            _tiltTween?.Kill();
        }
    }
}
