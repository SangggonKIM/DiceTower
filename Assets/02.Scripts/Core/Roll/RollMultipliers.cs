namespace Game.Core
{
    // 주사위 점수 합(sum)에 곱해지는 굴림 전체 배율들(흔들기 제외). 내역 줄에 하나씩 보인다.
    public readonly struct RollMultipliers
    {
        public RollMultipliers(double comboMultiplier, double goldMultiplier, double milestoneMultiplier, double itemMultiplier)
        {
            ComboMultiplier = comboMultiplier;
            GoldMultiplier = goldMultiplier;
            MilestoneMultiplier = milestoneMultiplier;
            ItemMultiplier = itemMultiplier;
        }

        public double ComboMultiplier { get; }

        public double GoldMultiplier { get; }

        public double MilestoneMultiplier { get; }

        public double ItemMultiplier { get; }
    }
}
