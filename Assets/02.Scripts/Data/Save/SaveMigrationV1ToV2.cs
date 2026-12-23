namespace Game.Data
{
    // version 2에서 아이템 필드가 생겼다. 기존 유저는 아이템 없이 시작하고, 이미 넘은 선물 상자 기준은 다음 굴림에서 한꺼번에 열린다.
    public sealed class SaveMigrationV1ToV2 : ISaveMigrationStep
    {
        private const int SourceVersion = 1;
        private const int TargetVersion = 2;

        public int FromVersion
        {
            get { return SourceVersion; }
        }

        public SaveData MigrateToNextVersion(SaveData saveData)
        {
            return new SaveData
            {
                Version = TargetVersion,
                Gold = saveData.Gold,
                TotalEarnedGold = saveData.TotalEarnedGold,
                BestRollGold = saveData.BestRollGold,
                RollCount = saveData.RollCount,
                PlayTimeSeconds = saveData.PlayTimeSeconds,
                IsCleared = saveData.IsCleared,
                DiceCounts = saveData.DiceCounts,
                UpgradeLevels = saveData.UpgradeLevels,
                AugmentIds = saveData.AugmentIds,
                ItemIds = new string[0],
                DiscoveredItemIds = new string[0],
                ClaimedGiftCount = 0,
            };
        }
    }
}
