using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 6절: gold = floor(Σ(눈 × 주사위 GoldMult) × (1 + Σ족보 보너스) × 마일스톤 배율)
    // 강화(PIP+, GOLD MULT, COMBO+), 증강, PERFECT, 흔들기 배율은 각 기능을 만들 때 이 공식에 더한다.
    public sealed class RollScoreCalculator
    {
        private const double BaseComboMultiplier = 1;

        private readonly ComboEvaluator _comboEvaluator;
        private readonly MilestoneSettings _milestone;

        public RollScoreCalculator(ComboEvaluator comboEvaluator, MilestoneSettings milestone)
        {
            _comboEvaluator = comboEvaluator;
            _milestone = milestone;
        }

        public RollResult CalculateRollResult(IReadOnlyList<RolledDie> rolledDice, int ownedDiceCount)
        {
            double diceScoreSum = 0;
            var faces = new List<int>(rolledDice.Count);
            foreach (RolledDie rolledDie in rolledDice)
            {
                diceScoreSum += rolledDie.Face * rolledDie.Dice.GoldMult;
                faces.Add(rolledDie.Face);
            }

            List<ComboHit> combos = _comboEvaluator.FindCombos(new DiceFaceCounts(faces));
            double comboMultiplier = BaseComboMultiplier + SumComboBonus(combos);
            double milestoneMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(ownedDiceCount, _milestone);
            double gold = Math.Floor(diceScoreSum * comboMultiplier * milestoneMultiplier);

            return new RollResult(rolledDice, diceScoreSum, combos, comboMultiplier, milestoneMultiplier, gold);
        }

        private static double SumComboBonus(List<ComboHit> combos)
        {
            double bonusSum = 0;
            foreach (ComboHit combo in combos)
            {
                bonusSum += combo.Bonus;
            }

            return bonusSum;
        }
    }
}
