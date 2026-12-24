using Game.Data;

namespace Game.Outgame.Upgrade
{
    public readonly struct UpgradeQuote
    {
        public UpgradeQuote(UpgradeRow upgrade, int level, int levelCount, double cost, bool isMaxLevel, bool canAfford)
        {
            Upgrade = upgrade;
            Level = level;
            LevelCount = levelCount;
            Cost = cost;
            IsMaxLevel = isMaxLevel;
            CanAfford = canAfford;
        }

        public UpgradeRow Upgrade { get; }

        public int Level { get; }

        // 이 견적으로 한 번에 오르는 레벨 수. 최대 레벨이면 0.
        public int LevelCount { get; }

        // LevelCount만큼 올리는 비용의 합. 최대 레벨이면 0.
        public double Cost { get; }

        public bool IsMaxLevel { get; }

        public bool CanAfford { get; }

        public bool CanPurchase
        {
            get { return !IsMaxLevel && CanAfford; }
        }
    }
}
