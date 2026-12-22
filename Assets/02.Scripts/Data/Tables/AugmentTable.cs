using System;
using System.Collections.Generic;

namespace Game.Data
{
    // 증강 (기획서 11절). 누적 획득 골드(EARNED)가 FirstThreshold, ×ThresholdGrowth, ... 를 넘을 때마다 ChoiceCount개 중 1개를 고른다.
    [Serializable]
    public sealed class AugmentTable
    {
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

    // 효과별 해석: OddFaceGoldMult/EvenFaceGoldMult = 홀/짝 실제 눈 주사위 골드 × Value,
    // ComboMult = Targets(ComboTable Id) 보너스 × Value, DiceGoldMult = Targets(DiceTable Id) 골드 × Value,
    // LuckySix = 실제 눈 6이면 Value점 적립 후 그 주사위만 1회 재굴림. Stackable이면 같은 증강을 여러 번 골라 곱으로 쌓인다.
    [Serializable]
    public sealed class AugmentRow
    {
        public string Id;
        public string Name;
        public string Description;
        public string Effect;
        public string[] Targets;
        public double Value;
        public bool Stackable;
    }

    public static class AugmentEffects
    {
        public const string OddFaceGoldMult = "OddFaceGoldMult";
        public const string EvenFaceGoldMult = "EvenFaceGoldMult";
        public const string ComboMult = "ComboMult";
        public const string DiceGoldMult = "DiceGoldMult";
        public const string LuckySix = "LuckySix";

        public static readonly string[] All = { OddFaceGoldMult, EvenFaceGoldMult, ComboMult, DiceGoldMult, LuckySix };
    }
}
