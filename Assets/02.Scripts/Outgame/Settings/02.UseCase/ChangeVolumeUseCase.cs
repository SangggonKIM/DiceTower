namespace Game.Outgame.Settings
{
    // 슬라이더를 움직이는 동안은 적용만 하고, 놓을 때 저장한다(WebGL에서 PlayerPrefs.Save는 디스크 쓰기라 자주 하지 않는다).
    public sealed class ChangeVolumeUseCase
    {
        private readonly SettingsManager _settingsManager;

        public ChangeVolumeUseCase(SettingsManager settingsManager)
        {
            _settingsManager = settingsManager;
        }

        public void PreviewVolume(VolumeChannel channel, float volume)
        {
            _settingsManager.ChangeVolume(channel, volume);
        }

        public void CommitVolume(VolumeChannel channel, float volume)
        {
            _settingsManager.ChangeVolume(channel, volume);
            _settingsManager.SaveVolume();
        }

        public void ToggleMute()
        {
            _settingsManager.ToggleMute();
            _settingsManager.SaveVolume();
        }
    }
}
