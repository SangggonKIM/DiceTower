using UnityEngine;

namespace Game.Outgame.Settings
{
    public sealed class PlayerPrefsSettingsRepository : ISettingsRepository
    {
        private const string MasterVolumeKey = "Settings.MasterVolume";
        private const string BgmVolumeKey = "Settings.BgmVolume";
        private const string SfxVolumeKey = "Settings.SfxVolume";
        private const string MutedKey = "Settings.Muted";

        // 기획서 20절: 볼륨 기본 80.
        private const float DefaultVolume = 0.8f;
        private const int MutedFlag = 1;
        private const int UnmutedFlag = 0;

        public VolumeSettings LoadVolume()
        {
            return new VolumeSettings(
                PlayerPrefs.GetFloat(MasterVolumeKey, DefaultVolume),
                PlayerPrefs.GetFloat(BgmVolumeKey, DefaultVolume),
                PlayerPrefs.GetFloat(SfxVolumeKey, DefaultVolume),
                PlayerPrefs.GetInt(MutedKey, UnmutedFlag) == MutedFlag);
        }

        public void SaveVolume(VolumeSettings volume)
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, volume.Master);
            PlayerPrefs.SetFloat(BgmVolumeKey, volume.Bgm);
            PlayerPrefs.SetFloat(SfxVolumeKey, volume.Sfx);
            PlayerPrefs.SetInt(MutedKey, volume.IsMuted ? MutedFlag : UnmutedFlag);
            PlayerPrefs.Save();
        }
    }
}
