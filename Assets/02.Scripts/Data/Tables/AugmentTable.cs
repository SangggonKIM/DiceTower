using System;
using System.Collections.Generic;

namespace Game.Data
{
    [Serializable]
    public sealed class AugmentTable
    {
        // 보유 골드가 아니라 누적 획득 골드 기준이다. k번째 기준 = FirstThreshold × ThresholdGrowth^(k - 1)
        public double FirstThreshold;
        public double ThresholdGrowth;
        public int ChoiceCount;
        public AugmentRow[] Augments;

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (FirstThreshold <= 0)
            {
                errors.Add("AugmentTable.FirstThreshold는 0보다 커야 한다.");
            }

            if (ThresholdGrowth <= 1)
            {
                errors.Add("AugmentTable.ThresholdGrowth는 1보다 커야 한다.");
            }

            if (ChoiceCount < 1)
            {
                errors.Add("AugmentTable.ChoiceCount는 1 이상이어야 한다.");
            }

            if (Augments == null || Augments.Length == 0)
            {
                errors.Add("AugmentTable.Augments가 비어 있다.");
                return errors;
            }

            if (Augments.Length < ChoiceCount)
            {
                errors.Add("AugmentTable: 증강 수가 ChoiceCount보다 적다.");
            }

            var ids = new HashSet<string>();
            foreach (AugmentRow row in Augments)
            {
                if (row == null || string.IsNullOrEmpty(row.Id))
                {
                    errors.Add("AugmentTable: Id가 없는 행이 있다.");
                    continue;
                }

                if (!ids.Add(row.Id))
                {
                    errors.Add($"AugmentTable: Id 중복 '{row.Id}'.");
                }

                if (Array.IndexOf(AugmentEffects.All, row.Effect) < 0)
                {
                    errors.Add($"AugmentTable '{row.Id}': 알 수 없는 Effect '{row.Effect}'.");
                }

                if (row.Value <= 0)
                {
                    errors.Add($"AugmentTable '{row.Id}': Value는 0보다 커야 한다.");
                }

                bool needsTargets = row.Effect == AugmentEffects.ComboMult || row.Effect == AugmentEffects.DiceGoldMult;
                if (needsTargets && (row.Targets == null || row.Targets.Length == 0))
                {
                    errors.Add($"AugmentTable '{row.Id}': {row.Effect}는 Targets가 필요하다.");
                }
            }

            return errors;
        }
    }

    [Serializable]
    public sealed class AugmentRow
    {
        public string Id;
        public string Name;
        public string Description;
        public string Effect;
        public string[] Targets;
        public double Value;

        // true면 같은 증강을 여러 번 골라 곱으로 쌓을 수 있다.
        public bool Stackable;
    }

    public static class AugmentEffects
    {
        // 강화로 올린 눈이 아니라 실제 눈이 홀/짝인 주사위의 골드 × Value
        public const string OddFaceGoldMult = "OddFaceGoldMult";
        public const string EvenFaceGoldMult = "EvenFaceGoldMult";

        // Targets = ComboTable Id
        public const string ComboMult = "ComboMult";

        // Targets = DiceTable Id
        public const string DiceGoldMult = "DiceGoldMult";

        // 실제 눈 6이면 Value점을 적립하고 그 주사위만 1회 다시 굴린다.
        public const string LuckySix = "LuckySix";

        public static readonly string[] All = { OddFaceGoldMult, EvenFaceGoldMult, ComboMult, DiceGoldMult, LuckySix };
    }
}
