using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 구매와 Genesis 공짜 주사위가 같은 확률표(DiceTable.Weight)로 종류를 정한다.
    public sealed class DiceKindRoller
    {
        private readonly DiceRow[] _dice;
        private readonly IRandomSource _randomSource;

        public DiceKindRoller(DiceTable diceTable, IRandomSource randomSource)
        {
            _dice = diceTable.Dice;
            _randomSource = randomSource;
        }

        public List<string> RollDiceIds(int quantity)
        {
            var diceIds = new List<string>(quantity);
            for (int order = 0; order < quantity; order++)
            {
                diceIds.Add(RollDice().Id);
            }

            return diceIds;
        }

        private DiceRow RollDice()
        {
            double totalWeight = 0;
            foreach (DiceRow dice in _dice)
            {
                totalWeight += dice.Weight;
            }

            double pick = _randomSource.NextDouble() * totalWeight;
            DiceRow lastWeighted = null;
            foreach (DiceRow dice in _dice)
            {
                if (dice.Weight <= 0)
                {
                    continue;
                }

                lastWeighted = dice;
                pick -= dice.Weight;
                if (pick < 0)
                {
                    return dice;
                }
            }

            return lastWeighted;
        }
    }
}
