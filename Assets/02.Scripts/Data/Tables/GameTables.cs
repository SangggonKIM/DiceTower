using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    // 부팅 때 받은 테이블 5종 묶음. 파싱과 검증을 통과해야만 만들어진다(기본값 대체 없음).
    public sealed class GameTables
    {
        private GameTables(DiceTable dice, UpgradeTable upgrade, ComboTable combo, AugmentTable augment, BalanceTable balance)
        {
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

        // jsonByKey: TableKeys.All의 키별 JSON 원문 (IApiClient.GetTablesAsync 결과). 실패하면 errors에 이유를 모두 담는다.
        public static bool TryCreate(IReadOnlyDictionary<string, string> jsonByKey, out GameTables tables, out IReadOnlyList<string> errors)
        {
            var list = new List<string>();
            tables = null;
            errors = list;

            if (jsonByKey == null)
            {
                list.Add("테이블 데이터가 없다.");
                return false;
            }

            DiceTable dice = Parse<DiceTable>(jsonByKey, TableKeys.Dice, list);
            UpgradeTable upgrade = Parse<UpgradeTable>(jsonByKey, TableKeys.Upgrade, list);
            ComboTable combo = Parse<ComboTable>(jsonByKey, TableKeys.Combo, list);
            AugmentTable augment = Parse<AugmentTable>(jsonByKey, TableKeys.Augment, list);
            BalanceTable balance = Parse<BalanceTable>(jsonByKey, TableKeys.Balance, list);
            if (list.Count > 0)
            {
                return false;
            }

            list.AddRange(dice.Validate());
            list.AddRange(upgrade.Validate());
            list.AddRange(combo.Validate());
            list.AddRange(augment.Validate());
            list.AddRange(balance.Validate());
            if (list.Count > 0)
            {
                return false;
            }

            ValidateReferences(dice, combo, augment, balance, list);
            if (list.Count > 0)
            {
                return false;
            }

            tables = new GameTables(dice, upgrade, combo, augment, balance);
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
            catch (ArgumentException e)
            {
                errors.Add($"{key}: JSON 형식 오류 - {e.Message}");
                return null;
            }
        }

        // 테이블 사이의 Id 참조가 실제로 있는지 확인한다.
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

            foreach (AugmentRow row in augment.Augments)
            {
                if (row.Targets == null)
                {
                    continue;
                }

                HashSet<string> pool = row.Effect == AugmentEffects.DiceGoldMult ? diceIds : comboIds;
                string poolName = row.Effect == AugmentEffects.DiceGoldMult ? "DiceTable" : "ComboTable";
                foreach (string target in row.Targets)
                {
                    if (!pool.Contains(target))
                    {
                        errors.Add($"AugmentTable '{row.Id}': Target '{target}'가 {poolName}에 없다.");
                    }
                }
            }
        }
    }
}
