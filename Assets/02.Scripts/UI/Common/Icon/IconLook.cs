using System;
using UnityEngine;

namespace Game.UI
{
    // 아이콘 하나의 움직임과 빛.
    [Serializable]
    public sealed class IconLook
    {
        [SerializeField] private Sprite _icon;
        [SerializeField] private IconMotionData _motion;
        [Tooltip("글로우와 빛을 받는 가장자리의 색.")]
        [SerializeField] private Color _lightColor = Color.white;
        [Tooltip("반짝임이 훑고 지나가는 간격. 보석과 금은 짧게 둔다.")]
        [SerializeField, Min(0.5f)] private float _sheenIntervalSeconds = 4f;

        public Sprite Icon
        {
            get { return _icon; }
        }

        public IconMotionData Motion
        {
            get { return _motion; }
        }

        public Color LightColor
        {
            get { return _lightColor; }
        }

        public float SheenIntervalSeconds
        {
            get { return _sheenIntervalSeconds; }
        }
    }
}
