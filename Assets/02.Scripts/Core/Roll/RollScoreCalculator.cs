using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 6절:
    // sum       = Σ (눈 + PIP+) × 주사위 GoldMult
    // comboMult = 1 + Σ족보 보너스 × COMBO+ 배율
    // gold      = floor(sum × comboMult × GOLD MULT × 마일스톤 배율 × 흔들기 배율)
    // 증강, PERFECT 배율은 각 기능을 만들 때 이 공식에 더한다.
    public sealed class RollScoreCalculator
    {
        private const double BaseComboMultiplier = 1;

        private readonly ComboEvaluator _comboEvaluator;
        private readonly MilestoneSettings _milestone;
        private readonly IUpgradeModifierSource _upgradeModifierSource;

        public RollScoreCalculator(ComboEvaluator comboEvaluator, MilestoneSettings milestone, IUpgradeModifierSource upgradeModifierSource)
        {
            _comboEvaluator = comboEvaluator;
            _milestone = milestone;
            _upgradeModifierSource = upgradeModifierSource;
        }

        public RollResult CalculateRollResult(IReadOnlyList<RolledDie> rolledDice, int ownedDiceCount, RollShake shake)
        {
            UpgradeModifiers upgrades = _upgradeModifierSource.CalculateModifiers();

            double diceScoreSum = 0;
            var faces = new List<int>(rolledDice.Count);
            foreach (RolledDie rolledDie in rolledDice)
            {
                diceScoreSum += (rolledDie.Face + upgrades.PipBonus) * rolledDie.Dice.GoldMult;
                faces.Add(rolledDie.Face);
            }

            List<ComboHit> combos = _comboEvaluator.FindCombos(new DiceFaceCounts(faces));
            double comboMultiplier = BaseComboMultiplier + SumComboBonus(combos) * upgrades.ComboBonusMultiplier;
            double milestoneMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(ownedDiceCount, _milestone);
            double gold = Math.Floor(diceScoreSum * comboMultiplier * upgrades.GoldMultiplier * milestoneMultiplier * shake.GoldMultiplier);

            return new RollResult(rolledDice, diceScoreSum, combos, comboMultiplier, upgrades.GoldMultiplier, milestoneMultiplier, shake, gold);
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
