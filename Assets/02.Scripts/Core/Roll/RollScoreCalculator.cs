using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 6절 + 19절 아이템:
    // sum       = Σ (눈 + PIP+ + 적립 보너스) × 주사위 GoldMult × 증강 배율(홀짝·종류) × 아이템 주사위 배율(DIAMOND, ROULETTE)
    // comboMult = 1 + Σ(족보 보너스 × 증강 족보 배율 × 아이템 족보 배율) × COMBO+ 배율
    // gold      = floor(sum × comboMult × GOLD MULT × 마일스톤 배율(+GOLD RESERVE) × 흔들기 배율 × 아이템 굴림 배율)
    public sealed class RollScoreCalculator
    {
        private const double BaseComboMultiplier = 1;

        private readonly ComboEvaluator _comboEvaluator;
        private readonly MilestoneSettings _milestone;
        private readonly IUpgradeModifierSource _upgradeModifierSource;
        private readonly IAugmentModifierSource _augmentModifierSource;
        private readonly ItemComboBooster _itemComboBooster = new ItemComboBooster();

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

        public RollResult CalculateRollResult(IReadOnlyList<RolledDie> rolledDice, int ownedDiceCount, RollShake shake, DiceGrant diceGrant, ItemModifiers items, ItemRollBonus itemBonus)
        {
            UpgradeModifiers upgrades = _upgradeModifierSource.CalculateModifiers();
            AugmentModifiers augments = _augmentModifierSource.CalculateModifiers();
            var itemTriggers = new List<ItemTrigger>(itemBonus.RollTriggers);

            double diceScoreSum = 0;
            var dieScores = new List<double>(rolledDice.Count);
            var faces = new List<int>(rolledDice.Count);
            foreach (RolledDie rolledDie in rolledDice)
            {
                double dieScore = CalculateDieScore(rolledDie, upgrades, augments, items, itemBonus);
                dieScores.Add(dieScore);
                diceScoreSum += dieScore;
                faces.Add(rolledDie.Face);
            }

            var faceCounts = new DiceFaceCounts(faces);
            AddDieTriggers(rolledDice, items, itemBonus, itemTriggers);
            List<ComboHit> combos = ApplyComboAugments(_comboEvaluator.FindCombos(faceCounts), augments);
            combos = _itemComboBooster.BoostCombos(combos, faceCounts, items, itemTriggers);
            double comboMultiplier = BaseComboMultiplier + SumComboBonus(combos) * upgrades.ComboBonusMultiplier;
            double milestoneMultiplier = EconomyCalculator.CalculateMilestoneMultiplier(ownedDiceCount, _milestone, items.MilestoneBonus);
            if (items.MilestoneBonusSource != null && milestoneMultiplier > 1)
            {
                itemTriggers.Add(new ItemTrigger(items.MilestoneBonusSource));
            }

            double gold = Math.Floor(diceScoreSum * comboMultiplier * upgrades.GoldMultiplier * milestoneMultiplier * shake.GoldMultiplier * itemBonus.RollMultiplier);
            var multipliers = new RollMultipliers(comboMultiplier, upgrades.GoldMultiplier, milestoneMultiplier, itemBonus.RollMultiplier);
            return new RollResult(rolledDice, dieScores, diceScoreSum, combos, multipliers, shake, diceGrant, itemTriggers, gold);
        }

        private double CalculateDieScore(RolledDie rolledDie, UpgradeModifiers upgrades, AugmentModifiers augments, ItemModifiers items, ItemRollBonus itemBonus)
        {
            double points = rolledDie.Face + upgrades.PipBonus + rolledDie.BonusPoints;
            double augmentMultiplier = augments.GetDieGoldMultiplier(rolledDie.Face, rolledDie.Dice.Id);
            double itemMultiplier = rolledDie.ItemGoldMultiplier * CalculateRouletteMultiplier(rolledDie, items, itemBonus);
            return points * rolledDie.Dice.GoldMult * augmentMultiplier * itemMultiplier;
        }

        private static double CalculateRouletteMultiplier(RolledDie rolledDie, ItemModifiers items, ItemRollBonus itemBonus)
        {
            bool isRouletteFace = items.RouletteFaceGold != null && rolledDie.Face == itemBonus.RouletteFace;
            return isRouletteFace ? items.RouletteFaceGold.Value : 1;
        }

        // 굴림 배율이 아닌 아이템(주사위에 붙는 효과)도 발동했으면 인벤토리 슬롯이 반응하도록 한 번씩 기록한다.
        private static void AddDieTriggers(IReadOnlyList<RolledDie> rolledDice, ItemModifiers items, ItemRollBonus itemBonus, List<ItemTrigger> itemTriggers)
        {
            DieItemMarks allMarks = DieItemMarks.None;
            bool hasRouletteFace = false;
            foreach (RolledDie rolledDie in rolledDice)
            {
                allMarks |= rolledDie.ItemMarks;
                hasRouletteFace |= rolledDie.Face == itemBonus.RouletteFace;
            }

            AddTriggerIf(itemTriggers, items.FaceFlip, (allMarks & DieItemMarks.FaceFlipped) != 0);
            AddTriggerIf(itemTriggers, items.WildFace, (allMarks & DieItemMarks.Wild) != 0);
            AddTriggerIf(itemTriggers, items.RandomDiceGold, (allMarks & DieItemMarks.Diamond) != 0);
            AddTriggerIf(itemTriggers, items.RouletteFaceGold, hasRouletteFace);
        }

        private static void AddTriggerIf(List<ItemTrigger> itemTriggers, ItemRow item, bool isTriggered)
        {
            if (item != null && isTriggered)
            {
                itemTriggers.Add(new ItemTrigger(item));
            }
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
