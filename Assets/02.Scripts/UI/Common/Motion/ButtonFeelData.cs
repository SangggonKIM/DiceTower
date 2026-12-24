using UnityEngine;

namespace Game.UI
{
    // 같은 비율로 움직이면 작은 버튼은 티가 안 나고 넓은 버튼은 끝이 크게 들린다. 그래서 긴 변의 길이에 따라 두 느낌을 섞는다.
    [CreateAssetMenu(fileName = "button_feel", menuName = "DiceTower/UI/Button Feel")]
    public sealed class ButtonFeelData : ScriptableObject
    {
        [Tooltip("긴 변이 이보다 짧으면 작은 버튼의 느낌 그대로(기준 해상도 px).")]
        [SerializeField, Min(1f)] private float _smallLength = 64f;
        [SerializeField] private ButtonPoseFeel _smallFeel = new ButtonPoseFeel();
        [Tooltip("긴 변이 이보다 길면 큰 버튼의 느낌 그대로(기준 해상도 px).")]
        [SerializeField, Min(1f)] private float _largeLength = 350f;
        [SerializeField] private ButtonPoseFeel _largeFeel = new ButtonPoseFeel();

        public ButtonPoseFeel MixFeelForSize(Vector2 buttonSize)
        {
            float longSide = Mathf.Max(buttonSize.x, buttonSize.y);
            return ButtonPoseFeel.Lerp(_smallFeel, _largeFeel, Mathf.InverseLerp(_smallLength, _largeLength, longSide));
        }
    }
}
