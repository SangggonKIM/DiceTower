using Game.Data;

namespace Game.Outgame.Upgrade
{
    public readonly struct UpgradeQuote
    {
        public UpgradeQuote(UpgradeRow upgrade, int level, double cost, bool isMaxLevel, bool canAfford)
        {
            Upgrade = upgrade;
            Level = level;
            Cost = cost;
            IsMaxLevel = isMaxLevel;
            CanAfford = canAfford;
        }

        public UpgradeRow Upgrade { get; }

        public int Level { get; }

        // 최대 레벨이면 0.
        public double Cost { get; }

        public bool IsMaxLevel { get; }

        public bool CanAfford { get; }

        public bool CanPurchase
        {
            get { return !IsMaxLevel && CanAfford; }
        }
    }
}
