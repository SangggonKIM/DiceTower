using System;

namespace Game.Data
{
    // JsonUtility는 Dictionary를 직렬화하지 못해서 Id별 값은 배열 항목으로 저장한다.
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 2;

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

        // version 2부터. 인벤토리 슬롯 순서 그대로의 보유 아이템, 도감에 등록된 아이템, 받은 선물 상자 수.
        public string[] ItemIds;
        public string[] DiscoveredItemIds;
        public int ClaimedGiftCount;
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
