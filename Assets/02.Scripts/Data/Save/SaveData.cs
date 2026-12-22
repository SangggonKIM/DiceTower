using System;

namespace Game.Data
{
    // JsonUtility는 Dictionary를 직렬화하지 못해서 Id별 값은 배열 항목으로 저장한다.
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version;
        public double Gold;
        public double TotalEarnedGold;
        public double BestRollGold;
        public int RollCount;
        public double PlayTimeSeconds;
        public bool IsCleared;
        public DiceCountEntry[] DiceCounts;
        public UpgradeLevelEntry[] UpgradeLevels;
        public string[] AugmentIds;
    }

    [Serializable]
    public sealed class DiceCountEntry
    {
        public string DiceId;
        public int Count;
    }

    [Serializable]
    public sealed class UpgradeLevelEntry
    {
        public string UpgradeId;
        public int Level;
    }
}
