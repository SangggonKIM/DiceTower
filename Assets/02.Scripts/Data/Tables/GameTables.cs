using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    public sealed class GameTables
    {
        private GameTables(DiceTable dice, UpgradeTable upgrade, ComboTable combo, AugmentTable augment, BalanceTable balance, ItemTable item)
        {
            Item = item;
            Dice = dice;
            Upgrade = upgrade;
            Combo = combo;
            Augment = augment;
            Balance = balance;
        }

        public DiceTable Dice { get; }

        public UpgradeTable Upgrade { get; }

        public ComboTable Combo { get; }

        public AugmentTable Augment { get; }

        public BalanceTable Balance { get; }

        public ItemTable Item { get; }

        public static bool TryCreate(IReadOnlyDictionary<string, string> jsonByKey, out GameTables tables, out IReadOnlyList<string> errors)
        {
            var collectedErrors = new List<string>();
            tables = null;
            errors = collectedErrors;

            if (jsonByKey == null)
            {
                collectedErrors.Add("테이블 데이터가 없다.");
                return false;
            }

            DiceTable dice = Parse<DiceTable>(jsonByKey, TableKeys.Dice, collectedErrors);
            UpgradeTable upgrade = Parse<UpgradeTable>(jsonByKey, TableKeys.Upgrade, collectedErrors);
            ComboTable combo = Parse<ComboTable>(jsonByKey, TableKeys.Combo, collectedErrors);
            AugmentTable augment = Parse<AugmentTable>(jsonByKey, TableKeys.Augment, collectedErrors);
            BalanceTable balance = Parse<BalanceTable>(jsonByKey, TableKeys.Balance, collectedErrors);
            ItemTable item = Parse<ItemTable>(jsonByKey, TableKeys.Item, collectedErrors);
            if (collectedErrors.Count > 0)
            {
                return false;
            }

            collectedErrors.AddRange(dice.Validate());
            collectedErrors.AddRange(upgrade.Validate());
            collectedErrors.AddRange(combo.Validate());
            collectedErrors.AddRange(augment.Validate());
            collectedErrors.AddRange(balance.Validate());
            collectedErrors.AddRange(item.Validate());
            if (collectedErrors.Count > 0)
            {
                return false;
            }

            ValidateReferences(dice, combo, augment, balance, collectedErrors);
            if (collectedErrors.Count > 0)
            {
                return false;
            }

            tables = new GameTables(dice, upgrade, combo, augment, balance, item);
            return true;
        }

        private static T Parse<T>(IReadOnlyDictionary<string, string> jsonByKey, string key, List<string> errors)
            where T : class
        {
            if (!jsonByKey.TryGetValue(key, out string json) || string.IsNullOrWhiteSpace(json))
            {
                errors.Add($"{key}: JSON이 없다.");
                return null;
            }

            try
            {
                // JsonUtility는 형식이 틀려도 null 대신 빈 객체를 줄 수 있어서, 빈 값은 각 Validate가 잡는다.
                T table = JsonUtility.FromJson<T>(json);
                if (table == null)
                {
                    errors.Add($"{key}: JSON을 읽지 못했다.");
                }

                return table;
            }
            catch (ArgumentException exception)
            {
                errors.Add($"{key}: JSON 형식 오류 - {exception.Message}");
                return null;
            }
        }

        private static void ValidateReferences(DiceTable dice, ComboTable combo, AugmentTable augment, BalanceTable balance, List<string> errors)
        {
            var diceIds = new HashSet<string>();
            foreach (DiceRow row in dice.Dice)
            {
                diceIds.Add(row.Id);
            }

            var comboIds = new HashSet<string>();
            foreach (ComboRow row in combo.Combos)
            {
                comboIds.Add(row.Id);
            }

            if (!diceIds.Contains(balance.StartDiceId))
            {
                errors.Add($"BalanceTable.StartDiceId '{balance.StartDiceId}'가 DiceTable에 없다.");
            }
            else if (!dice.ListRankLadderIds(balance.StartDiceId).Contains(balance.RankUp.TopDiceId))
            {
                errors.Add($"BalanceTable.RankUp.TopDiceId '{balance.RankUp.TopDiceId}'가 시작 주사위의 RankUpTo 사다리 위에 없다.");
            }

            foreach (AugmentRow row in augment.Augments)
            {
                if (row.Targets == null)
                {
                    continue;
                }

                HashSet<string> targetIds = row.Effect == AugmentEffects.DiceGoldMult ? diceIds : comboIds;
                string targetTableName = row.Effect == AugmentEffects.DiceGoldMult ? "DiceTable" : "ComboTable";
                foreach (string target in row.Targets)
                {
                    if (!targetIds.Contains(target))
                    {
                        errors.Add($"AugmentTable '{row.Id}': Target '{target}'가 {targetTableName}에 없다.");
                    }
                }
            }
        }
    }
}
