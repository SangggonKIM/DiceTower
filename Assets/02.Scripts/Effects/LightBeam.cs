using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 빛기둥 하나. 바닥에서 위로 빠르게 솟은 뒤 옅어진다. BeamSpawner가 풀에서 꺼내 쓴다.
    public sealed class LightBeam : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer _beamRenderer;
        [SerializeField] private float _riseSeconds = 0.15f;
        [SerializeField] private float _fadeSeconds = 0.55f;

        private Sequence _sequence;

        public void Play(Vector2 bottomPosition, float width, float height, Color color, Action<LightBeam> onFinished)
        {
            transform.position = bottomPosition;
            transform.localScale = new Vector3(width, 0f, 1f);
            _beamRenderer.color = color;

            _sequence = DOTween.Sequence()
                .Append(transform.DOScaleY(height, _riseSeconds).SetEase(Ease.OutQuad))
                .Append(_beamRenderer.DOFade(0f, _fadeSeconds).SetEase(Ease.InQuad))
                .Join(transform.DOScaleX(0f, _fadeSeconds).SetEase(Ease.InQuad))
                .OnComplete(() => onFinished(this));
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _sequence?.Kill();
        }
    }
}
