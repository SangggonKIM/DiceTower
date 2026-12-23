using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class OneShotFlipbookView : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _framesPerSecond = 18f;

        public Tween CreatePlayTween()
        {
            float duration = _frames.Length / _framesPerSecond;
            return ValueTween.Create(0f, _frames.Length, duration, ShowFrame)
                .OnStart(() => _image.enabled = true)
                .OnComplete(() => _image.enabled = false);
        }

        private void ShowFrame(float playedFrames)
        {
            _image.sprite = _frames[Mathf.Min((int)playedFrames, _frames.Length - 1)];
        }
    }
}
