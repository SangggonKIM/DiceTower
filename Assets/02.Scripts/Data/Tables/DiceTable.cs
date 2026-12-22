using System;
using System.Collections.Generic;

namespace Game.Data
{
    // 주사위 종류와 희귀도 (기획서 7절). JsonUtility로 읽으므로 public 필드 이름이 곧 JSON 키다.
    [Serializable]
    public sealed class DiceTable
    {
        public DiceRow[] Dice;

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (Dice == null || Dice.Length == 0)
            {
                errors.Add("DiceTable.Dice가 비어 있다.");
                return errors;
            }

            var ids = new HashSet<string>();
            double totalWeight = 0;
            foreach (DiceRow row in Dice)
            {
                if (row == null || string.IsNullOrEmpty(row.Id))
                {
                    errors.Add("DiceTable: Id가 없는 행이 있다.");
                    continue;
                }

                if (!ids.Add(row.Id))
                {
                    errors.Add($"DiceTable: Id 중복 '{row.Id}'.");
                }

                if (Array.IndexOf(Rarities.All, row.Rarity) < 0)
                {
                    errors.Add($"DiceTable '{row.Id}': 알 수 없는 Rarity '{row.Rarity}'.");
                }

                if (Array.IndexOf(DiceEffects.All, row.Effect) < 0)
                {
                    errors.Add($"DiceTable '{row.Id}': 알 수 없는 Effect '{row.Effect}'.");
                }

                if (row.Weight < 0)
                {
                    errors.Add($"DiceTable '{row.Id}': Weight는 0 이상이어야 한다.");
                }

                if (row.GoldMult <= 0)
                {
                    errors.Add($"DiceTable '{row.Id}': GoldMult는 0보다 커야 한다.");
                }

                if (row.FaceWeights == null || row.FaceWeights.Length != 6)
                {
                    errors.Add($"DiceTable '{row.Id}': FaceWeights는 눈 1~6에 대한 6개 값이어야 한다.");
                }
                else
                {
                    double faceSum = 0;
                    foreach (double w in row.FaceWeights)
                    {
                        if (w < 0)
                        {
                            errors.Add($"DiceTable '{row.Id}': FaceWeights에 음수가 있다.");
                        }

                        faceSum += w;
                    }

                    if (faceSum <= 0)
                    {
                        errors.Add($"DiceTable '{row.Id}': FaceWeights 합이 0이다.");
                    }
                }

                if (row.Effect == DiceEffects.Explosive && (row.EffectTargetCount < 1 || row.EffectValue <= 0))
                {
                    errors.Add($"DiceTable '{row.Id}': Explosive는 EffectTargetCount >= 1, EffectValue > 0 이어야 한다.");
                }

                totalWeight += row.Weight;
            }

            if (totalWeight <= 0)
            {
                errors.Add("DiceTable: 가중치 합이 0이라 구매 시 뽑을 수 없다.");
            }

            foreach (DiceRow row in Dice)
            {
                if (row != null && !string.IsNullOrEmpty(row.RankUpTo) && !ids.Contains(row.RankUpTo))
                {
                    errors.Add($"DiceTable '{row.Id}': RankUpTo '{row.RankUpTo}'가 없는 주사위다.");
                }
            }

            return errors;
        }
    }

    [Serializable]
    public sealed class DiceRow
    {
        public string Id;
        public string Name;

        // Rarities 중 하나. LUCK 강화는 Common을 제외한 등급의 가중치를 올린다.
        public string Rarity;

        // 구매/Genesis 획득 시 뽑힐 가중치 (합이 100일 필요는 없다)
        public double Weight;

        // 이 주사위의 점수 배율 (Golden 2)
        public double GoldMult;

        // 눈 1~6이 나올 상대 가중치. 균등이면 [1,1,1,1,1,1]
        public double[] FaceWeights;

        // DiceEffects 중 하나
        public string Effect;

        // Explosive: 눈을 올려 줄 가까운 주사위 수
        public int EffectTargetCount;

        // Explosive: 올려 줄 눈 수 (최대 6에서 멈춤)
        public double EffectValue;

        // Genesis가 통이 꽉 찼을 때 이 주사위를 승급시킬 대상 Id. 비어 있으면 승급 대상이 아니다.
        public string RankUpTo;

        // 연출 색 (#RRGGBB)
        public string Color;
    }

    public static class Rarities
    {
        public const string Common = "Common";
        public const string Uncommon = "Uncommon";
        public const string Rare = "Rare";
        public const string Epic = "Epic";
        public const string Legendary = "Legendary";

        public static readonly string[] All = { Common, Uncommon, Rare, Epic, Legendary };
    }

    public static class DiceEffects
    {
        public const string None = "None";
        public const string Explosive = "Explosive";
        public const string Genesis = "Genesis";

        public static readonly string[] All = { None, Explosive, Genesis };
    }
}
