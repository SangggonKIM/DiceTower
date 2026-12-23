using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 주사위를 따라다니는 표시(PERFECT 링, 성공 모서리). 크기는 주사위 크기에 대한 배율로 둔다.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DieMarkerView : MonoBehaviour, IPoolable
    {
        private const float DefaultSizeFactor = 1f;

        [SerializeField] private SpriteRenderer _renderer;

        private float _sizeFactor = DefaultSizeFactor;
        private Tween _sizeTween;

        public float SpriteWorldSize
        {
            get { return _renderer.sprite.bounds.size.x; }
        }

        public void SetSizeFactor(float sizeFactor)
        {
            _sizeFactor = sizeFactor;
        }

        public Tween TweenSizeFactor(float targetSizeFactor, float durationSeconds)
        {
            _sizeTween?.Kill();
            _sizeTween = DOTween.To(() => _sizeFactor, factor => _sizeFactor = factor, targetSizeFactor, durationSeconds)
                .SetEase(Ease.Linear);
            return _sizeTween;
        }

        public void FollowDie(DiePose pose, float spriteWorldSize)
        {
            float scale = pose.Size * _sizeFactor / spriteWorldSize;
            Transform markerTransform = transform;
            markerTransform.localPosition = pose.Position;
            markerTransform.localScale = new Vector3(scale, scale, 1f);
        }

        public void OnRentFromPool()
        {
            _sizeFactor = DefaultSizeFactor;
        }

        public void OnReturnToPool()
        {
            _sizeTween?.Kill();
            _sizeTween = null;
        }
    }
}
