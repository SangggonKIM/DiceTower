namespace Game.Data
{
    public interface ISaveMigrationStep
    {
        int FromVersion { get; }

        SaveData MigrateToNextVersion(SaveData saveData);
    }
}
