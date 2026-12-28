using System;
using Game.Common;
using Game.Outgame.Settings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 20절 설정 창: 톱니 버튼·ESC로 열고, 열려 있는 동안 굴림을 막는다. M키는 창이 닫혀 있어도 음소거를 바꾼다.
    // 열려 있는 동안 배경음은 물속에서 듣는 것처럼 먹먹해진다. SFX는 슬라이더를 놓을 때 미리 듣기 소리를 낸다.
    public sealed class SettingsView : ViewBase, IModalScreen
    {
        [SerializeField] private PopupToggle _popupToggle;
        [SerializeField] private VolumeSliderView[] _volumeSliders;
        [SerializeField] private Toggle _muteToggle;
        [SerializeField] private MuteSwitchView _muteSwitch;
        [SerializeField] private SfxData _muteSwitchSfx;
        [SerializeField] private SfxData _previewSfx;
        [Tooltip("칩이 굴러 LED 한 칸을 넘을 때마다 난다. 볼륨이 클수록 음이 높다.")]
        [SerializeField] private SfxData _tickSfx;
        [SerializeField, Range(0.1f, 3f)] private float _lowestTickPitch = 0.8f;
        [SerializeField, Range(0.1f, 3f)] private float _highestTickPitch = 1.5f;

        private SettingsManager _settingsManager;
        private ChangeVolumeUseCase _changeVolumeUseCase;
        private ISfxPlayer _sfxPlayer;
        private IBgmMuffler _bgmMuffler;

        public event Action OnClosed;

        public bool IsRollBlocked
        {
            get { return _popupToggle.IsOpen; }
        }

        public void Construct(SettingsManager settingsManager, ChangeVolumeUseCase changeVolumeUseCase, ISfxPlayer sfxPlayer, IBgmMuffler bgmMuffler)
        {
            _settingsManager = settingsManager;
            _changeVolumeUseCase = changeVolumeUseCase;
            _sfxPlayer = sfxPlayer;
            _bgmMuffler = bgmMuffler;
            foreach (VolumeSliderView volumeSlider in _volumeSliders)
            {
                volumeSlider.Bind(_changeVolumeUseCase.PreviewVolume, CommitVolume, PlayTick);
            }

            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _settingsManager.OnVolumeChanged += RenderVolume;
            _popupToggle.OnOpened += MuffleBgm;
            _popupToggle.OnClosed += RestoreBgm;
            _popupToggle.OnClosed += NotifyClosed;
            _muteToggle.onValueChanged.AddListener(ToggleMuteByCheckbox);
            RenderVolume(_settingsManager.Volume);
        }

        protected override void Unsubscribe()
        {
            _settingsManager.OnVolumeChanged -= RenderVolume;
            _popupToggle.OnOpened -= MuffleBgm;
            _popupToggle.OnClosed -= RestoreBgm;
            _popupToggle.OnClosed -= NotifyClosed;
            _muteToggle.onValueChanged.RemoveListener(ToggleMuteByCheckbox);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_changeVolumeUseCase != null && keyboard != null && keyboard.mKey.wasPressedThisFrame)
            {
                FlipMute();
            }
        }

        private void RenderVolume(VolumeSettings volume)
        {
            foreach (VolumeSliderView volumeSlider in _volumeSliders)
            {
                volumeSlider.Render(volume.GetVolume(volumeSlider.Channel), volume.IsMuted);
            }

            _muteToggle.SetIsOnWithoutNotify(volume.IsMuted);
            _muteSwitch.Render(volume.IsMuted);
        }

        private void PlayTick(float volume)
        {
            _sfxPlayer.PlaySfx(_tickSfx, SfxShape.AtPitch(1f, Mathf.Lerp(_lowestTickPitch, _highestTickPitch, volume)));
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
                FlipMute();
            }
        }

        private void FlipMute()
        {
            _changeVolumeUseCase.ToggleMute();
            _sfxPlayer.PlaySfxFromHit(_muteSwitchSfx);
        }

        private void MuffleBgm()
        {
            _bgmMuffler.SetBgmMuffled(true);
        }

        private void RestoreBgm()
        {
            _bgmMuffler.SetBgmMuffled(false);
        }

        private void NotifyClosed()
        {
            OnClosed?.Invoke();
        }
    }
}
