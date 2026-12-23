using System;
using Game.Core;

namespace Game.Outgame.Settings
{
    // 볼륨 설정을 들고 오디오에 적용한다. 음소거 중에는 Master만 0으로 보낸다.
    public sealed class SettingsManager
    {
        private const float MutedVolume = 0f;

        private readonly ISettingsRepository _repository;
        private readonly IAudioVolume _audioVolume;

        public SettingsManager(ISettingsRepository repository, IAudioVolume audioVolume)
        {
            _repository = repository;
            _audioVolume = audioVolume;
            Volume = repository.LoadVolume();
            ApplyAllVolumes();
        }

        public event Action<VolumeSettings> OnVolumeChanged;

        public VolumeSettings Volume { get; private set; }

        public void ChangeVolume(VolumeChannel channel, float volume)
        {
            Volume = Volume.WithVolume(channel, Math.Clamp(volume, 0f, 1f));
            ApplyAllVolumes();
            OnVolumeChanged?.Invoke(Volume);
        }

        public void ToggleMute()
        {
            Volume = Volume.WithMuted(!Volume.IsMuted);
            ApplyAllVolumes();
            OnVolumeChanged?.Invoke(Volume);
        }

        public void SaveVolume()
        {
            _repository.SaveVolume(Volume);
        }

        private void ApplyAllVolumes()
        {
            _audioVolume.SetMasterVolume(Volume.IsMuted ? MutedVolume : Volume.Master);
            _audioVolume.SetBgmVolume(Volume.Bgm);
            _audioVolume.SetSfxVolume(Volume.Sfx);
        }
    }
}
