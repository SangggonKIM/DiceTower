using UnityEngine;

namespace Game.Effects
{
    /// <summary>스프라이트 시트를 일정한 속도로 반복 재생한다.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _framesPerSecond = 10f;

        private int _shownIndex = -1;

        private void Update()
        {
            if (_frames == null || _frames.Length == 0)
            {
                return;
            }

            // 배속(SPEED)과 히트스톱에 배경 조명이 따라 빨라지거나 멈추지 않도록 실제 시간을 쓴다.
            // 모두 같은 시계를 보므로 나눠 둔 시트끼리도 박자가 맞는다.
            int index = (int)(Time.unscaledTimeAsDouble * _framesPerSecond) % _frames.Length;
            if (index == _shownIndex)
            {
                return;
            }

            _shownIndex = index;
            _renderer.sprite = _frames[index];
        }
    }
}
