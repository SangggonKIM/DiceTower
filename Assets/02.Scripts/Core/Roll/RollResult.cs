using System.Collections.Generic;

namespace Game.Core
{
    public sealed class RollResult
    {
        public RollResult(
            IReadOnlyList<RolledDie> rolledDice,
            double diceScoreSum,
            int perfectDieCount,
            IReadOnlyList<ComboHit> combos,
            double comboMultiplier,
            double goldMultiplier,
            double milestoneMultiplier,
            RollShake shake,
            double gold)
        {
            RolledDice = rolledDice;
            DiceScoreSum = diceScoreSum;
            PerfectDieCount = perfectDieCount;
            Combos = combos;
            ComboMultiplier = comboMultiplier;
            GoldMultiplier = goldMultiplier;
            MilestoneMultiplier = milestoneMultiplier;
            Shake = shake;
            Gold = gold;
        }

        public IReadOnlyList<RolledDie> RolledDice { get; }

        public double DiceScoreSum { get; }

        public int PerfectDieCount { get; }

        public IReadOnlyList<ComboHit> Combos { get; }

        public double ComboMultiplier { get; }

        public double GoldMultiplier { get; }

        public double MilestoneMultiplier { get; }

        public RollShake Shake { get; }

        public double Gold { get; }
    }
}
