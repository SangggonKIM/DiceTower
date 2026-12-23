using Game.Data;

namespace Game.Core
{
    public readonly struct DiceDropRate
    {
        public DiceDropRate(DiceRow dice, double probability)
        {
            Dice = dice;
            Probability = probability;
        }

        public DiceRow Dice { get; }

        // 0~1
        public double Probability { get; }
    }
}
