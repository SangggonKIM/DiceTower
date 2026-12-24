using Game.Data;

namespace Game.UI
{
    // 주사위 점수 합 뒤에 붙는 보너스 하나. 족보는 족보 배율에 더해지고, 배수(GOLD, 아이템 등)는 곱해진다.
    public sealed class ScoreBonus
    {
        private const double NoMultiplier = 1;

        private ScoreBonus(BreakdownLine line, ComboTier tier, double addedComboMultiplier, double multiplier)
        {
            Line = line;
            Tier = tier;
            AddedComboMultiplier = addedComboMultiplier;
            Multiplier = multiplier;
        }

        public BreakdownLine Line { get; }

        // 흔들림·플래시 단계.
        public ComboTier Tier { get; }

        public double AddedComboMultiplier { get; }

        public double Multiplier { get; }

        public bool IsCombo
        {
            get { return AddedComboMultiplier > 0; }
        }

        // 족보 +0.5와 배수 x1.5를 같은 세기로 보고 줄을 세운다.
        public double Strength
        {
            get { return IsCombo ? NoMultiplier + AddedComboMultiplier : Multiplier; }
        }

        public static ScoreBonus AddCombo(double addedMultiplier, BreakdownLine line, ComboTier tier)
        {
            return new ScoreBonus(line, tier, addedMultiplier, NoMultiplier);
        }

        public static ScoreBonus Multiply(double multiplier, BreakdownLine line, ComboTier tier)
        {
            return new ScoreBonus(line, tier, 0, multiplier);
        }
    }
}
