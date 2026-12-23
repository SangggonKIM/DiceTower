using System;
using Game.Common;
using Game.Outgame.Settings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 20절 설정 창: 톱니 버튼·ESC로 열고, 열려 있는 동안 굴림을 막는다. M키는 창이 닫혀 있어도 음소거를 바꾼다.
    // SFX는 슬라이더를 놓을 때 미리 듣기 소리를 낸다.
    public sealed class SettingsView : ViewBase, IModalScreen
    {
        [SerializeField] private PopupToggle _popupToggle;
        [SerializeField] private VolumeSliderView[] _volumeSliders;
        [SerializeField] private Toggle _muteToggle;
        [SerializeField] private SfxData _previewSfx;

        private SettingsManager _settingsManager;
        private ChangeVolumeUseCase _changeVolumeUseCase;
        private ISfxPlayer _sfxPlayer;

        public event Action OnClosed;

        public bool IsRollBlocked
        {
            get { return _popupToggle.IsOpen; }
        }

        public void Construct(SettingsManager settingsManager, ChangeVolumeUseCase changeVolumeUseCase, ISfxPlayer sfxPlayer)
        {
            _settingsManager = settingsManager;
            _changeVolumeUseCase = changeVolumeUseCase;
            _sfxPlayer = sfxPlayer;
            foreach (VolumeSliderView volumeSlider in _volumeSliders)
            {
                volumeSlider.Bind(_changeVolumeUseCase.PreviewVolume, CommitVolume);
            }

            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _settingsManager.OnVolumeChanged += RenderVolume;
            _popupToggle.OnClosed += NotifyClosed;
            _muteToggle.onValueChanged.AddListener(ToggleMuteByCheckbox);
            RenderVolume(_settingsManager.Volume);
        }

        protected override void Unsubscribe()
        {
            _settingsManager.OnVolumeChanged -= RenderVolume;
            _popupToggle.OnClosed -= NotifyClosed;
            _muteToggle.onValueChanged.RemoveListener(ToggleMuteByCheckbox);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_changeVolumeUseCase != null && keyboard != null && keyboard.mKey.wasPressedThisFrame)
            {
                _changeVolumeUseCase.ToggleMute();
            }
        }

        private void RenderVolume(VolumeSettings volume)
        {
            foreach (VolumeSliderView volumeSlider in _volumeSliders)
            {
                volumeSlider.Render(volume.GetVolume(volumeSlider.Channel));
            }

            _muteToggle.SetIsOnWithoutNotify(volume.IsMuted);
        }

        private void CommitVolume(VolumeChannel channel, float volume)
        {
            _changeVolumeUseCase.CommitVolume(channel, volume);
            if (channel == VolumeChannel.Sfx)
            {
                _sfxPlayer.PlaySfx(_previewSfx);
            }
        }

        private void ToggleMuteByCheckbox(bool isMuted)
        {
            if (isMuted != _settingsManager.Volume.IsMuted)
            {
                _changeVolumeUseCase.ToggleMute();
            }
        }

        private void NotifyClosed()
        {
            OnClosed?.Invoke();
        }
    }
}
