using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 켜져 있는 동안 그림을 계속 돌려 넘긴다. 배속과 히트스톱에 흔들리지 않게 실제 시간을 쓴다.
    public sealed class ImageLoopView : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite[] _frames;
        [SerializeField, Min(0.1f)] private float _framesPerSecond = 8f;

        private void Update()
        {
            int frameIndex = (int)(Time.unscaledTimeAsDouble * _framesPerSecond) % _frames.Length;
            _image.sprite = _frames[frameIndex];
        }
    }
}
