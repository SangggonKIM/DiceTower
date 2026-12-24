using UnityEngine;

namespace Game.UI
{
    // 색을 원래 색 둘레로 돌린다. hueRange 1이면 무지개 전체, 작으면 비슷한 색 사이만 오간다.
    public static class HueCycle
    {
        private const float MaxSaturation = 0.62f;

        // phase: 1마다 한 바퀴.
        public static Color Shift(Color color, float hueRange, float phase)
        {
            if (hueRange <= 0f)
            {
                return color;
            }

            Color.RGBToHSV(color, out float hue, out float saturation, out float brightness);
            float shiftedHue = Mathf.Repeat(hue + (Mathf.Sin(phase * Mathf.PI * 2f) * hueRange * 0.5f), 1f);
            return Color.HSVToRGB(shiftedHue, Mathf.Min(saturation, MaxSaturation), brightness);
        }
    }
}
