using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 주사위 면 위를 지나가는 비스듬한 빛줄기 하나. 가장자리에서는 옅어서 면 밖으로 새어 보이지 않는다.
    public sealed class LightSweep : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer _streakRenderer;
        [SerializeField] private float _sweepSeconds = 0.24f;
        [SerializeField] private float _widthPerDieSize = 0.22f;
        [SerializeField] private float _heightPerDieSize = 0.9f;
        [SerializeField] private float _travelPerDieSize = 0.7f;
        [SerializeField, Range(0f, 1f)] private float _peakAlpha = 0.9f;

        private Tween _sweepTween;
        private Func<Vector2> _findCenter;
        private float _travel;

        public void Play(Func<Vector2> findCenter, float dieSize, Action<LightSweep> onFinished)
        {
            _findCenter = findCenter;
            _travel = dieSize * _travelPerDieSize;
            transform.localScale = new Vector3(dieSize * _widthPerDieSize, dieSize * _heightPerDieSize, 1f);
            _sweepTween = DOTween.To(() => 0f, Sweep, 1f, _sweepSeconds)
                .SetEase(Ease.InOutSine)
                .OnComplete(() => onFinished(this));
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _sweepTween?.Kill();
        }

        private void Sweep(float progress)
        {
            transform.position = _findCenter() + (Vector2.right * ((progress - 0.5f) * _travel));
            Color color = _streakRenderer.color;
            color.a = Mathf.Sin(progress * Mathf.PI) * _peakAlpha;
            _streakRenderer.color = color;
        }

        private void OnDestroy()
        {
            _sweepTween?.Kill();
        }
    }
}
