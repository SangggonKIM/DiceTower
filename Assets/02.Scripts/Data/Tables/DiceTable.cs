using System;
using System.Collections.Generic;

namespace Game.Data
{
    // JsonUtility는 public 필드 이름을 JSON 키로 쓰므로, 필드 이름을 바꾸면 Title Data도 같이 바꿔야 한다.
    [Serializable]
    public sealed class DiceTable
    {
        private const int FaceCount = 6;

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

                if (row.FaceWeights == null || row.FaceWeights.Length != FaceCount)
                {
                    errors.Add($"DiceTable '{row.Id}': FaceWeights는 눈 1~6에 대한 6개 값이어야 한다.");
                }
                else
                {
                    double faceSum = 0;
                    foreach (double faceWeight in row.FaceWeights)
                    {
                        if (faceWeight < 0)
                        {
                            errors.Add($"DiceTable '{row.Id}': FaceWeights에 음수가 있다.");
                        }

                        faceSum += faceWeight;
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

        // startDiceId에서 RankUpTo를 따라간 승급 사다리(시작 포함, 낮은 등급 → 높은 등급). 순환하면 거기서 멈춘다.
        public List<string> ListRankLadderIds(string startDiceId)
        {
            var rankUpToById = new Dictionary<string, string>();
            foreach (DiceRow row in Dice)
            {
                rankUpToById[row.Id] = row.RankUpTo;
            }

            var ladderIds = new List<string>();
            string currentId = startDiceId;
            while (!string.IsNullOrEmpty(currentId) && rankUpToById.ContainsKey(currentId) && !ladderIds.Contains(currentId))
            {
                ladderIds.Add(currentId);
                currentId = rankUpToById[currentId];
            }

            return ladderIds;
        }
    }

    [Serializable]
    public sealed class DiceRow
    {
        public string Id;
        public string Name;
        public string Rarity;

        // 상대 가중치라 합이 100일 필요는 없다.
        public double Weight;

        public double GoldMult;
        public double[] FaceWeights;
        public string Effect;
        public int EffectTargetCount;

        // 올린 눈은 6을 넘지 않는다.
        public double EffectValue;

        // 비어 있으면 Genesis 승급 대상이 아니다.
        public string RankUpTo;

        // #RRGGBB
        public string Color;

        // 몸통을 Color 한 색이 아니라 무지갯빛으로 그린다. Color는 글자와 파티클에 쓴다.
        public bool IsPrismatic
        {
            get { return Effect == DiceEffects.Genesis; }
        }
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
