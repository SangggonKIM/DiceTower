using System;
using System.Collections.Generic;

namespace Game.Data
{
    // 강화 (기획서 10절). 비용 = ceil(BaseCost × Growth^현재레벨)
    [Serializable]
    public sealed class UpgradeTable
    {
        public UpgradeRow[] Upgrades;

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (Upgrades == null || Upgrades.Length == 0)
            {
                errors.Add("UpgradeTable.Upgrades가 비어 있다.");
                return errors;
            }

            var ids = new HashSet<string>();
            foreach (UpgradeRow row in Upgrades)
            {
                if (row == null || string.IsNullOrEmpty(row.Id))
                {
                    errors.Add("UpgradeTable: Id가 없는 행이 있다.");
                    continue;
                }

                if (!ids.Add(row.Id))
                {
                    errors.Add($"UpgradeTable: Id 중복 '{row.Id}'.");
                }

                if (Array.IndexOf(UpgradeEffects.All, row.Effect) < 0)
                {
                    errors.Add($"UpgradeTable '{row.Id}': 알 수 없는 Effect '{row.Effect}'.");
                }

                if (row.BaseCost <= 0)
                {
                    errors.Add($"UpgradeTable '{row.Id}': BaseCost는 0보다 커야 한다.");
                }

                if (row.Growth <= 1)
                {
                    errors.Add($"UpgradeTable '{row.Id}': Growth는 1보다 커야 한다.");
                }

                if (row.MaxLevel < 1)
                {
                    errors.Add($"UpgradeTable '{row.Id}': MaxLevel은 1 이상이어야 한다.");
                }
            }

            return errors;
        }
    }

    // 효과별 값 해석 (UpgradeEffects 참고)
    [Serializable]
    public sealed class UpgradeRow
    {
        public string Id;
        public string Name;
        public string Description;
        public string Effect;
        public double BaseCost;
        public double Growth;
        public int MaxLevel;
        public double BaseValue;
        public double ValuePerLevel;
        public double MinValue;
    }

    public static class UpgradeEffects
    {
        // 눈 점수 + ValuePerLevel × 레벨 (실제 눈은 그대로)
        public const string PipBonus = "PipBonus";

        // 골드 배율 = ValuePerLevel ^ 레벨 (복리)
        public const string GoldMult = "GoldMult";

        // Common 외 등급 가중치 × (1 + ValuePerLevel × 레벨)
        public const string Luck = "Luck";

        // 족보 보너스 × (1 + ValuePerLevel × 레벨)
        public const string ComboBonus = "ComboBonus";

        // 레벨 0 = 잠김. 간격 = max(MinValue, BaseValue - ValuePerLevel × (레벨 - 1)) 초
        public const string AutoRoll = "AutoRoll";

        public static readonly string[] All = { PipBonus, GoldMult, Luck, ComboBonus, AutoRoll };
    }
}
