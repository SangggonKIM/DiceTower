using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 6절:
    // sum       = Σ (눈 + PIP+) × 주사위 GoldMult × PERFECT 배율(성공한 주사위만)
    // comboMult = 1 + Σ족보 보너스 × COMBO+ 배율
    // gold      = floor(sum × comboMult × GOLD MULT × 마일스톤 배율 × 흔들기 배율)
    // 증강 배율은 증강을 만들 때 이 공식에 더한다.
    public sealed class RollScoreCalculator
    {
        private const double BaseComboMultiplier = 1;
        private const double NoPerfectMultiplier = 1;

        private readonly ComboEvaluator _comboEvaluator;
        private readonly MilestoneSettings _milestone;
        private readonly IUpgradeModifierSource _upgradeModifierSource;
        private readonly double _perfectMultiplier;

        public RollScoreCalculator(
            ComboEvaluator comboEvaluator,
            MilestoneSettings milestone,
            PerfectSettings perfect,
            IUpgradeModifierSource upgradeModifierSource)
        {
            _comboEvaluator = comboEvaluator;
            _milestone = milestone;
            _perfectMultiplier = perfect.GoldMult;
            _upgradeModifierSource = upgradeModifierSource;
        }

        public RollResult CalculateRollResult(IReadOnlyList<RolledDie> rolledDice, int ownedDiceCount, RollShake shake)
        {
            UpgradeModifiers upgrades = _upgradeModifierSource.CalculateModifiers();

            double diceScoreSum = 0;
            int perfectDieCount = 0;
            var faces = new List<int>(rolledDice.Count);
            foreach (RolledDie rolledDie in rolledDice)
            {
                double perfectMultiplier = rolledDie.IsPerfect ? _perfectMultiplier : NoPerfectMultiplier;
                diceScoreSum += (rolledDie.Face + upgrades.PipBonus) * rolledDie.Dice.GoldMult * perfectMultiplier;
                perfectDieCount += rolledDie.IsPerfect ? 1 : 0;
                faces.Add(rolledDie.Face);
            }

            List<ComboHit> combos = _comboEvaluator.FindCombos(new DiceFaceCounts(faces));
            double comboMultiplier = BaseComboMultiplier + SumComboBonus(combos) * upgrades.ComboBonusMultiplier;
            double milestoneMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(ownedDiceCount, _milestone);
            double gold = Math.Floor(diceScoreSum * comboMultiplier * upgrades.GoldMultiplier * milestoneMultiplier * shake.GoldMultiplier);

            return new RollResult(rolledDice, diceScoreSum, perfectDieCount, combos, comboMultiplier, upgrades.GoldMultiplier, milestoneMultiplier, shake, gold);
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
