using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class OneShotFlipbookView : MonoBehaviour
    {
        // 첫 장은 아직 작은 점이라, 다 퍼진 두 번째 장부터 보여 줘야 그 프레임에 바뀌는 것을 가린다.
        private const int CoveringFrame = 1;

        [SerializeField] private Image _image;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _framesPerSecond = 18f;

        public Tween CreatePlayTween()
        {
            return CreatePlayTween(0);
        }

        public Tween CreateBurstTween()
        {
            return CreatePlayTween(CoveringFrame);
        }

        public void Hide()
        {
            _image.enabled = false;
        }

        private Tween CreatePlayTween(int firstFrame)
        {
            float duration = (_frames.Length - firstFrame) / _framesPerSecond;
            return ValueTween.Create(firstFrame, _frames.Length, duration, ShowFrame)
                .OnStart(() => _image.enabled = true)
                .OnComplete(Hide);
        }

        private void ShowFrame(float playedFrames)
        {
            _image.sprite = _frames[Mathf.Min((int)playedFrames, _frames.Length - 1)];
        }
    }
}
