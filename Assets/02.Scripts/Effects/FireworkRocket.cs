using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 솟아오르는 폭죽 불씨 하나. 정점에 닿으면 onApex를 부르고 풀로 돌아간다.
    public sealed class FireworkRocket : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer _rocketRenderer;
        [SerializeField] private Sprite[] _trailFrames;
        [SerializeField, Min(1f)] private float _framesPerSecond = 18f;

        private Tween _riseTween;

        public void Play(Vector2 from, Vector2 apex, Color color, float riseSeconds, float scale, Action<FireworkRocket, Vector2> onApex)
        {
            transform.position = from;
            transform.localScale = Vector3.one * scale;
            transform.up = apex - from;
            _rocketRenderer.color = color;
            _riseTween = transform.DOMove(apex, riseSeconds)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => onApex(this, apex));
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _riseTween?.Kill();
        }

        private void Update()
        {
            _rocketRenderer.sprite = _trailFrames[(int)(Time.time * _framesPerSecond) % _trailFrames.Length];
        }

        private void OnDestroy()
        {
            _riseTween?.Kill();
        }
    }
}
