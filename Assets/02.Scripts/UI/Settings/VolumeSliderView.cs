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

        [SerializeField] private VolumeChannel _channel;
        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private SliderReleaseNotifier _releaseNotifier;

        private Action<VolumeChannel, float> _volumeMoved;
        private Action<VolumeChannel, float> _volumeReleased;

        public VolumeChannel Channel
        {
            get { return _channel; }
        }

        public void Bind(Action<VolumeChannel, float> volumeMoved, Action<VolumeChannel, float> volumeReleased)
        {
            _volumeMoved = volumeMoved;
            _volumeReleased = volumeReleased;
            _slider.onValueChanged.AddListener(MoveVolume);
            _releaseNotifier.OnReleased += ReleaseVolume;
        }

        public void Render(float volume)
        {
            float sliderValue = Mathf.Round(volume * SliderScale);
            _slider.SetValueWithoutNotify(sliderValue);
            _valueText.text = sliderValue.ToString("0");
        }

        private void MoveVolume(float sliderValue)
        {
            _volumeMoved?.Invoke(_channel, sliderValue / SliderScale);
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
