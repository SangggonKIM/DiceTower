using System.Collections.Generic;

namespace Game.Data
{
    public sealed class SaveMigrator
    {
        private const int FirstVersion = 1;

        private readonly Dictionary<int, ISaveMigrationStep> _stepsByFromVersion = new Dictionary<int, ISaveMigrationStep>();

        public SaveMigrator(IEnumerable<ISaveMigrationStep> migrationSteps)
        {
            foreach (ISaveMigrationStep migrationStep in migrationSteps)
            {
                _stepsByFromVersion.Add(migrationStep.FromVersion, migrationStep);
            }
        }

        public bool TryMigrate(SaveData saveData, out SaveData migratedSaveData, out string error)
        {
            migratedSaveData = null;
            if (saveData == null)
            {
                error = "저장 데이터가 비어 있다.";
                return false;
            }

            if (saveData.Version < FirstVersion || saveData.Version > SaveData.CurrentVersion)
            {
                error = $"알 수 없는 저장 버전 {saveData.Version}.";
                return false;
            }

            SaveData current = saveData;
            while (current.Version < SaveData.CurrentVersion)
            {
                if (!_stepsByFromVersion.TryGetValue(current.Version, out ISaveMigrationStep migrationStep))
                {
                    error = $"저장 버전 {current.Version}을 변환할 규칙이 없다.";
                    return false;
                }

                SaveData next = migrationStep.MigrateToNextVersion(current);
                if (next == null || next.Version <= current.Version)
                {
                    error = $"저장 버전 {current.Version} 변환 결과의 버전이 올라가지 않았다.";
                    return false;
                }

                current = next;
            }

            migratedSaveData = current;
            error = string.Empty;
            return true;
        }
    }
}
