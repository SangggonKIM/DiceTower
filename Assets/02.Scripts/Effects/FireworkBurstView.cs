using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 터진 폭죽 하나. 시트를 한 번 넘기고 풀로 돌아간다. 히트스톱 동안에는 가장 밝은 장에서 멈춰 보인다.
    public sealed class FireworkBurstView : MonoBehaviour, IPoolable
    {
        private static readonly int CoreColorId = Shader.PropertyToID("_CoreColor");

        [SerializeField] private SpriteRenderer _renderer;

        private MaterialPropertyBlock _coreColorBlock;
        private Tween _playing;

        public void Play(FireworkStyleData style, Vector2 position, Color color, Color coreColor, Action<FireworkBurstView> onFinished)
        {
            transform.position = position;
            _renderer.flipX = UnityEngine.Random.value < 0.5f;
            _renderer.color = color;
            _renderer.sprite = style.GetFrame(0);
            _coreColorBlock ??= new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(_coreColorBlock);
            _coreColorBlock.SetColor(CoreColorId, coreColor);
            _renderer.SetPropertyBlock(_coreColorBlock);

            _playing = DOVirtual.Float(0f, style.FrameCount, style.Seconds, playedFrames => _renderer.sprite = style.GetFrame((int)playedFrames))
                .SetEase(Ease.Linear)
                .OnComplete(() => onFinished(this));
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _playing?.Kill();
        }

        private void OnDestroy()
        {
            _playing?.Kill();
        }
    }
}
