namespace Game.Core
{
    // 강화 효과를 모두 반영한 값. 강화가 하나도 없을 때의 값(효과 없음)에서 시작한다.
    public sealed class UpgradeModifiers
    {
        public double PipBonus { get; set; }

        public double GoldMultiplier { get; set; } = 1;

        public double LuckWeightMultiplier { get; set; } = 1;

        public double ComboBonusMultiplier { get; set; } = 1;

        public bool IsAutoRollUnlocked { get; set; }

        public double AutoRollIntervalSeconds { get; set; }
    }
}
