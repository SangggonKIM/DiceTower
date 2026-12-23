using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 구매와 Genesis 공짜 주사위가 같은 확률표(DiceTable.Weight)로 종류를 정한다. LUCK 강화는 Common 외 등급의 가중치에 곱한다.
    public sealed class DiceKindRoller
    {
        private readonly DiceRow[] _dice;
        private readonly IRandomSource _randomSource;
        private readonly IUpgradeModifierSource _upgradeModifierSource;

        public DiceKindRoller(DiceTable diceTable, IRandomSource randomSource, IUpgradeModifierSource upgradeModifierSource)
        {
            _dice = diceTable.Dice;
            _randomSource = randomSource;
            _upgradeModifierSource = upgradeModifierSource;
        }

        public List<string> RollDiceIds(int quantity)
        {
            double luckWeightMultiplier = _upgradeModifierSource.CalculateModifiers().LuckWeightMultiplier;
            var diceIds = new List<string>(quantity);
            for (int order = 0; order < quantity; order++)
            {
                diceIds.Add(RollDice(luckWeightMultiplier).Id);
            }

            return diceIds;
        }

        private DiceRow RollDice(double luckWeightMultiplier)
        {
            double totalWeight = 0;
            foreach (DiceRow dice in _dice)
            {
                totalWeight += CalculateWeight(dice, luckWeightMultiplier);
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
                pick -= CalculateWeight(dice, luckWeightMultiplier);
                if (pick < 0)
                {
                    return dice;
                }
            }

            return lastWeighted;
        }

        private static double CalculateWeight(DiceRow dice, double luckWeightMultiplier)
        {
            return dice.Rarity == Rarities.Common ? dice.Weight : dice.Weight * luckWeightMultiplier;
        }
    }
}
