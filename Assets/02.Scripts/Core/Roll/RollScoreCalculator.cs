using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 6절:
    // sum       = Σ (눈 + PIP+ + 적립 보너스) × 주사위 GoldMult × 증강 배율(홀짝·종류)
    // comboMult = 1 + Σ(족보 보너스 × 증강 족보 배율) × COMBO+ 배율
    // gold      = floor(sum × comboMult × GOLD MULT × 마일스톤 배율 × 흔들기 배율)
    public sealed class RollScoreCalculator
    {
        private const double BaseComboMultiplier = 1;

        private readonly ComboEvaluator _comboEvaluator;
        private readonly MilestoneSettings _milestone;
        private readonly IUpgradeModifierSource _upgradeModifierSource;
        private readonly IAugmentModifierSource _augmentModifierSource;

        public RollScoreCalculator(
            ComboEvaluator comboEvaluator,
            MilestoneSettings milestone,
            IUpgradeModifierSource upgradeModifierSource,
            IAugmentModifierSource augmentModifierSource)
        {
            _comboEvaluator = comboEvaluator;
            _milestone = milestone;
            _upgradeModifierSource = upgradeModifierSource;
            _augmentModifierSource = augmentModifierSource;
        }

        public RollResult CalculateRollResult(IReadOnlyList<RolledDie> rolledDice, int ownedDiceCount, RollShake shake, DiceGrant diceGrant)
        {
            UpgradeModifiers upgrades = _upgradeModifierSource.CalculateModifiers();
            AugmentModifiers augments = _augmentModifierSource.CalculateModifiers();

            double diceScoreSum = 0;
            var faces = new List<int>(rolledDice.Count);
            foreach (RolledDie rolledDie in rolledDice)
            {
                diceScoreSum += CalculateDieScore(rolledDie, upgrades, augments);
                faces.Add(rolledDie.Face);
            }

            List<ComboHit> combos = ApplyComboAugments(_comboEvaluator.FindCombos(new DiceFaceCounts(faces)), augments);
            double comboMultiplier = BaseComboMultiplier + SumComboBonus(combos) * upgrades.ComboBonusMultiplier;
            double milestoneMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(ownedDiceCount, _milestone);
            double gold = Math.Floor(diceScoreSum * comboMultiplier * upgrades.GoldMultiplier * milestoneMultiplier * shake.GoldMultiplier);

            return new RollResult(rolledDice, diceScoreSum, combos, comboMultiplier, upgrades.GoldMultiplier, milestoneMultiplier, shake, diceGrant, gold);
        }

        private double CalculateDieScore(RolledDie rolledDie, UpgradeModifiers upgrades, AugmentModifiers augments)
        {
            double points = rolledDie.Face + upgrades.PipBonus + rolledDie.BonusPoints;
            double augmentMultiplier = augments.GetDieGoldMultiplier(rolledDie.Face, rolledDie.Dice.Id);
            return points * rolledDie.Dice.GoldMult * augmentMultiplier;
        }

        // 내역 줄에 증강이 반영된 보너스가 보이도록 ComboHit 자체의 보너스를 바꾼다.
        private static List<ComboHit> ApplyComboAugments(List<ComboHit> combos, AugmentModifiers augments)
        {
            var augmentedCombos = new List<ComboHit>(combos.Count);
            foreach (ComboHit combo in combos)
            {
                double multiplier = augments.GetComboBonusMultiplier(combo.Combo.Id);
                augmentedCombos.Add(new ComboHit(combo.Combo, combo.HitCount, combo.Bonus * multiplier));
            }

            return augmentedCombos;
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
