using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class GlowPulseView : MonoBehaviour
    {
        private const float BrightnessSteps = 6f;

        [SerializeField] private Image _glowImage;
        [SerializeField] private float _pulseSeconds = 1.6f;
        [SerializeField, Range(0f, 1f)] private float _dimmestBrightness = 0.45f;
        [SerializeField, Range(0f, 1f)] private float _phase;

        private void Update()
        {
            float wave = 0.5f + 0.5f * Mathf.Sin((Time.unscaledTime / _pulseSeconds + _phase) * Mathf.PI * 2f);
            float brightness = Mathf.Round(Mathf.Lerp(_dimmestBrightness, 1f, wave) * BrightnessSteps) / BrightnessSteps;
            _glowImage.color = new Color(1f, 1f, 1f, brightness);
        }
    }
}
