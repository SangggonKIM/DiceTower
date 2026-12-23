using System;
using System.Collections.Generic;

namespace Game.Data
{
    // 주사위가 수백 개라 족보는 "눈 값별 개수"로 판정하고, 여러 족보가 동시에 달성된다.
    [Serializable]
    public sealed class ComboTable
    {
        public ComboRow[] Combos;

        // false면 스트레이트는 가장 높은 것 하나만 인정한다.
        public bool StraightStack;

        // MaxBonus 오름차순이고, 마지막 단계가 그 이상 전부를 맡는다.
        public ComboTier[] Tiers;

        // 기획서 6절: 보너스가 단계 MaxBonus 미만이면 그 단계(+0.5 미만 시안 / +1.5 미만 초록 / +5 미만 마젠타 / 그 이상 노랑).
        public ComboTier FindTier(double bonus)
        {
            foreach (ComboTier tier in Tiers)
            {
                if (bonus < tier.MaxBonus)
                {
                    return tier;
                }
            }

            return Tiers[Tiers.Length - 1];
        }

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (Combos == null || Combos.Length == 0)
            {
                errors.Add("ComboTable.Combos가 비어 있다.");
                return errors;
            }

            var ids = new HashSet<string>();
            foreach (ComboRow row in Combos)
            {
                if (row == null || string.IsNullOrEmpty(row.Id))
                {
                    errors.Add("ComboTable: Id가 없는 행이 있다.");
                    continue;
                }

                if (!ids.Add(row.Id))
                {
                    errors.Add($"ComboTable: Id 중복 '{row.Id}'.");
                }

                if (Array.IndexOf(ComboKinds.All, row.Kind) < 0)
                {
                    errors.Add($"ComboTable '{row.Id}': 알 수 없는 Kind '{row.Kind}'.");
                }

                if (row.Bonus < 0 || row.ExtraBonusPerDie < 0)
                {
                    errors.Add($"ComboTable '{row.Id}': 보너스는 0 이상이어야 한다.");
                }

                if (row.Kind != ComboKinds.FullHouse && row.Size < 1)
                {
                    errors.Add($"ComboTable '{row.Id}': Size는 1 이상이어야 한다.");
                }

                if (row.Kind == ComboKinds.Straight && row.Size > 6)
                {
                    errors.Add($"ComboTable '{row.Id}': 스트레이트 길이는 6을 넘을 수 없다.");
                }
            }

            if (Tiers == null || Tiers.Length == 0)
            {
                errors.Add("ComboTable.Tiers가 비어 있다.");
            }
            else
            {
                for (int i = 1; i < Tiers.Length; i++)
                {
                    if (Tiers[i].MaxBonus <= Tiers[i - 1].MaxBonus)
                    {
                        errors.Add("ComboTable.Tiers: MaxBonus는 오름차순이어야 한다.");
                        break;
                    }
                }
            }

            return errors;
        }
    }

    [Serializable]
    public sealed class ComboRow
    {
        public string Id;
        public string Name;
        public string Kind;
        public int Size;
        public double Bonus;
        public double ExtraBonusPerDie;
    }

    [Serializable]
    public sealed class ComboTier
    {
        public double MaxBonus;
        public string Color;

        // 0 없음, 1 흔들림, 2 큰 흔들림
        public int Shake;
        public bool Flash;
    }

    public static class ComboKinds
    {
        // 같은 눈이 정확히 Size개
        public const string Group = "Group";

        // 같은 눈이 Size개 이상, 초과 1개당 ExtraBonusPerDie
        public const string Yacht = "Yacht";

        // 같은 눈 3개 이상 그룹 + 다른 눈 2개 이상 그룹 (Size 미사용)
        public const string FullHouse = "FullHouse";

        // 연속된 눈 Size개
        public const string Straight = "Straight";

        // 주사위가 Size개 이상이고 전부 같은 눈
        public const string AllSame = "AllSame";

        public static readonly string[] All = { Group, Yacht, FullHouse, Straight, AllSame };
    }
}
