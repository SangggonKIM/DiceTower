namespace Game.Outgame.Settings
{
    public interface ISettingsRepository
    {
        VolumeSettings LoadVolume();

        void SaveVolume(VolumeSettings volume);
    }
}
