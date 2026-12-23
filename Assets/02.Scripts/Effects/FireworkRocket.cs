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
        [SerializeField] private float _riseSecondsMin = 0.6f;
        [SerializeField] private float _riseSecondsMax = 0.95f;

        private Tween _riseTween;

        public void Play(Vector2 from, Vector2 apex, Color color, Action<FireworkRocket, Vector2> onApex)
        {
            transform.position = from;
            _rocketRenderer.color = color;
            float riseSeconds = UnityEngine.Random.Range(_riseSecondsMin, _riseSecondsMax);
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
    }
}
