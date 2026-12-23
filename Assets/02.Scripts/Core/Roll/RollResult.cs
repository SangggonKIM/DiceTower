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
            DiceGrant diceGrant,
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
            DiceGrant = diceGrant;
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

        // Genesis로 얻은 공짜 주사위와 승급. 정산 뒤 보유 수에 더해지고 다음 굴림부터 통에 들어간다.
        public DiceGrant DiceGrant { get; }

        public double Gold { get; }
    }
}
