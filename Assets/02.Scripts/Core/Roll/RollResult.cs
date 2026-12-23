using System.Collections.Generic;

namespace Game.Core
{
    public sealed class RollResult
    {
        private readonly RollMultipliers _multipliers;

        public RollResult(
            IReadOnlyList<RolledDie> rolledDice,
            IReadOnlyList<double> dieScores,
            double diceScoreSum,
            IReadOnlyList<ComboHit> combos,
            RollMultipliers multipliers,
            RollShake shake,
            DiceGrant diceGrant,
            IReadOnlyList<ItemTrigger> itemTriggers,
            double gold)
        {
            RolledDice = rolledDice;
            DieScores = dieScores;
            DiceScoreSum = diceScoreSum;
            Combos = combos;
            _multipliers = multipliers;
            Shake = shake;
            DiceGrant = diceGrant;
            ItemTriggers = itemTriggers;
            Gold = gold;
        }

        public IReadOnlyList<RolledDie> RolledDice { get; }

        // RolledDice와 같은 순서. 합이 DiceScoreSum이다.
        public IReadOnlyList<double> DieScores { get; }

        public double DiceScoreSum { get; }

        public IReadOnlyList<ComboHit> Combos { get; }

        public double ComboMultiplier
        {
            get { return _multipliers.ComboMultiplier; }
        }

        public double GoldMultiplier
        {
            get { return _multipliers.GoldMultiplier; }
        }

        public double MilestoneMultiplier
        {
            get { return _multipliers.MilestoneMultiplier; }
        }

        public RollShake Shake { get; }

        // Genesis로 얻은 공짜 주사위와 승급. 정산 뒤 보유 수에 더해지고 다음 굴림부터 통에 들어간다.
        public DiceGrant DiceGrant { get; }

        // 이번 굴림에서 발동한 아이템. 굴림 배율(RollMultiplier > 1)인 것만 내역 줄에 보인다.
        public IReadOnlyList<ItemTrigger> ItemTriggers { get; }

        public double Gold { get; }
    }
}
