using DG.Tweening;
using UnityEngine;

namespace Game.Common
{
    // 부를 때마다 처음부터 한 번 넘기고 사라지는 월드 스프라이트 연출.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class OneShotSpriteFlipbook : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _framesPerSecond = 20f;

        private Tween _playing;

        public void Play()
        {
            _playing?.Kill();
            _renderer.enabled = true;
            ShowFrame(0f);
            _playing = DOTween.To(() => 0f, ShowFrame, _frames.Length, _frames.Length / _framesPerSecond)
                .SetEase(Ease.Linear)
                .OnComplete(Hide);
        }

        private void OnDisable()
        {
            _playing?.Kill();
            Hide();
        }

        private void Hide()
        {
            _renderer.enabled = false;
        }

        private void ShowFrame(float playedFrames)
        {
            _renderer.sprite = _frames[Mathf.Min((int)playedFrames, _frames.Length - 1)];
        }
    }
}
