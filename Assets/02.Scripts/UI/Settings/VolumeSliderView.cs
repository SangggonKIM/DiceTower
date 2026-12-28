using System;
using Game.Outgame.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 볼륨 슬라이더 한 줄(0~100). 구독은 SettingsView가 맡고, 줄은 값을 그리고 움직임·놓음만 알린다.
    public sealed class VolumeSliderView : MonoBehaviour
    {
        private const float SliderScale = 100f;
        private const int LedCount = 20;

        [SerializeField] private VolumeChannel _channel;
        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private SliderReleaseNotifier _releaseNotifier;
        [SerializeField] private VolumeChipView _chip;

        private Action<VolumeChannel, float> _volumeMoved;
        private Action<VolumeChannel, float> _volumeReleased;
        private Action<float> _ledChanged;
        private int _litLedCount;

        public VolumeChannel Channel
        {
            get { return _channel; }
        }

        public void Bind(Action<VolumeChannel, float> volumeMoved, Action<VolumeChannel, float> volumeReleased, Action<float> ledChanged)
        {
            _ledChanged = ledChanged;
            _volumeMoved = volumeMoved;
            _volumeReleased = volumeReleased;
            _slider.onValueChanged.AddListener(MoveVolume);
            _releaseNotifier.OnReleased += ReleaseVolume;
        }

        public void Render(float volume, bool isMuted)
        {
            float sliderValue = Mathf.Round(volume * SliderScale);
            _slider.SetValueWithoutNotify(sliderValue);
            _valueText.text = sliderValue.ToString("0");
            _litLedCount = CountLitLeds(volume);
            _chip.RollTo(volume);
            _chip.SetMuted(isMuted);
        }

        private void MoveVolume(float sliderValue)
        {
            float volume = sliderValue / SliderScale;
            bool isLedChanged = CountLitLeds(volume) != _litLedCount;
            _volumeMoved?.Invoke(_channel, volume);
            if (isLedChanged)
            {
                _chip.PopReadout();
                _ledChanged?.Invoke(volume);
            }
        }

        private static int CountLitLeds(float volume)
        {
            return Mathf.RoundToInt(volume * LedCount);
        }

        private void ReleaseVolume()
        {
            _volumeReleased?.Invoke(_channel, _slider.value / SliderScale);
        }

        private void OnDestroy()
        {
            _slider.onValueChanged.RemoveListener(MoveVolume);
            _releaseNotifier.OnReleased -= ReleaseVolume;
        }
    }
}
