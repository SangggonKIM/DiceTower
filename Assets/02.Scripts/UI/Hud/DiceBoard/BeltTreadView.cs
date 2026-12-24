using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 왼쪽으로 흐르는 컨베이어 벨트. 옮긴 거리만큼만 그림을 넘겨서 벨트와 위에 얹힌 물건이 함께 움직인다.
    public sealed class BeltTreadView : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite[] _frames;
        [Tooltip("그림 한 장마다 벨트가 흐르는 거리(기준 해상도 px).")]
        [SerializeField, Min(0.5f)] private float _pixelsPerFrame = 2f;

        public void ShowTravel(float travelledPixels)
        {
            int frameIndex = Mathf.FloorToInt(travelledPixels / _pixelsPerFrame) % _frames.Length;
            _image.sprite = _frames[frameIndex];
        }
    }
}
