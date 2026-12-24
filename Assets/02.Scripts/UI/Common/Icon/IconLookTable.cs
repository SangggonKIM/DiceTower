using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    // 아이템·증강 아이콘의 움직임과 빛을 한곳에서 조절한다.
    [CreateAssetMenu(fileName = "icon_looks", menuName = "DiceTower/UI/Icon Look Table")]
    public sealed class IconLookTable : ScriptableObject
    {
        [Tooltip("픽셀 아트답게 뚝뚝 끊기는 박자.")]
        [SerializeField, Range(4f, 30f)] private float _framesPerSecond = 12f;

        [Header("빛")]
        [SerializeField, Min(0.1f)] private float _lightLapSeconds = 5f;
        [SerializeField, Min(0.1f)] private float _glowBreathSeconds = 2.4f;
        [SerializeField, Range(0f, 1f)] private float _dimmestGlow = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _brightestGlow = 0.75f;
        [SerializeField, Min(0.05f)] private float _sheenTravelSeconds = 0.5f;

        [Header("발동·획득·마우스 올림 때 터지는 빛")]
        [SerializeField, Min(0.05f)] private float _flareSeconds = 0.6f;
        [SerializeField, Range(0f, 3f)] private float _flareGlow = 1.4f;

        [SerializeField] private IconLook[] _looks;

        private Dictionary<Sprite, IconLook> _lookByIcon;

        public float FramesPerSecond
        {
            get { return _framesPerSecond; }
        }

        public float LightLapSeconds
        {
            get { return _lightLapSeconds; }
        }

        public float SheenTravelSeconds
        {
            get { return _sheenTravelSeconds; }
        }

        // 꾸밈을 정하지 않은 아이콘은 null. 움직이지 않는 그림으로 보인다.
        public IconLook FindLook(Sprite icon)
        {
            if (_lookByIcon == null)
            {
                IndexLooks();
            }

            return icon != null && _lookByIcon.TryGetValue(icon, out IconLook look) ? look : null;
        }

        public float CalculateGlow(float awakeSeconds, float secondsSinceFlare)
        {
            float breath = 0.5f + (0.5f * Mathf.Sin(awakeSeconds / _glowBreathSeconds * Mathf.PI * 2f));
            float flare = Mathf.Clamp01(1f - (secondsSinceFlare / _flareSeconds));
            return Mathf.Lerp(_dimmestGlow, _brightestGlow, breath) + (_flareGlow * flare * flare);
        }

        private void IndexLooks()
        {
            _lookByIcon = new Dictionary<Sprite, IconLook>(_looks.Length);
            foreach (IconLook look in _looks)
            {
                _lookByIcon[look.Icon] = look;
            }
        }

        // 인스펙터에서 줄을 바꾸면 다음에 찾을 때 다시 만든다.
        private void OnValidate()
        {
            _lookByIcon = null;
        }
    }
}
