using System;
using System.Collections.Generic;

namespace Game.Data
{
    [Serializable]
    public sealed class ItemTable
    {
        public int InventorySize;

        // k번째 선물 상자 = 보유 주사위 round(GiftBaseDice × k^GiftExponent)개째 주사위(기획서 19-1절).
        public double GiftBaseDice;
        public double GiftExponent;
        public ItemRow[] Items;

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (InventorySize < 1)
            {
                errors.Add("ItemTable.InventorySize는 1 이상이어야 한다.");
            }

            if (GiftBaseDice < 1)
            {
                errors.Add("ItemTable.GiftBaseDice는 1 이상이어야 한다.");
            }

            if (GiftExponent <= 0)
            {
                errors.Add("ItemTable.GiftExponent는 0보다 커야 한다.");
            }

            if (Items == null || Items.Length == 0)
            {
                errors.Add("ItemTable.Items가 비어 있다.");
                return errors;
            }

            var ids = new HashSet<string>();
            foreach (ItemRow row in Items)
            {
                if (row == null || string.IsNullOrEmpty(row.Id))
                {
                    errors.Add("ItemTable: Id가 없는 행이 있다.");
                    continue;
                }

                if (!ids.Add(row.Id))
                {
                    errors.Add($"ItemTable: Id 중복 '{row.Id}'.");
                }

                if (Array.IndexOf(ItemEffects.All, row.Effect) < 0)
                {
                    errors.Add($"ItemTable '{row.Id}': 알 수 없는 Effect '{row.Effect}'.");
                }

                if (string.IsNullOrEmpty(row.Icon))
                {
                    errors.Add($"ItemTable '{row.Id}': Icon이 없다.");
                }
            }

            return errors;
        }
    }

    // 효과마다 쓰는 칸이 다르다. 어떤 칸을 어떻게 읽는지는 ItemEffects 상수의 주석을 따른다.
    [Serializable]
    public sealed class ItemRow
    {
        public string Id;
        public string Name;
        public string Description;

        // 04.Sprites/Items 아래 스프라이트 이름(ItemIconLibrary가 찾는다).
        public string Icon;
        public string Effect;
        public double Value;
        public double Ratio;
        public int Count;
        public double Seconds;
        public double MinSeconds;
    }

    public static class ItemEffects
    {
        // 전체 굴림 수가 Count의 배수인 굴림의 골드 × Value
        public const string EveryNthRollGoldMult = "EveryNthRollGoldMult";

        // 굴림마다 Ratio 확률로 골드 × Value
        public const string ChanceRollGoldMult = "ChanceRollGoldMult";

        // Ratio 확률로 × Value, 성공하면 다시 시도(최대 Count번)
        public const string DoubleUpChain = "DoubleUpChain";

        // 보너스가 가장 큰 족보 1줄 × Value
        public const string TopComboMult = "TopComboMult";

        // 실제 눈 1~6이 모두 나오면 모든 족보 보너스 × Value
        public const string AllFacesComboMult = "AllFacesComboMult";

        // 실제 눈 Count가 나오면 눈 Value로 바꾼다(족보·홀짝 판정 전)
        public const string FaceFlip = "FaceFlip";

        // 굴림마다 주사위 Ratio 비율(최소 1개)을 골라 골드 × Value
        public const string RandomDiceGoldMult = "RandomDiceGoldMult";

        // 토스 때 눈 하나를 골라 그 눈 주사위 골드 × Value
        public const string RouletteFaceGoldMult = "RouletteFaceGoldMult";

        // 굴림마다 주사위 Ratio 비율을 가장 많이 나온 눈으로 바꾼다
        public const string WildFace = "WildFace";

        // 마일스톤 배율마다 + Value
        public const string MilestoneBonus = "MilestoneBonus";

        // 주사위 가격 × Value
        public const string DicePriceMult = "DicePriceMult";

        // IDLE 동안 실제 시간 Seconds마다 최고 굴림 골드 × Ratio를 받는다
        public const string IdleGoldInterest = "IdleGoldInterest";

        // 자동 굴림 해금(미해금이면 간격 Seconds), 간격 × Ratio(최소 MinSeconds), 자동 굴림 골드 × Value
        public const string AutoRollBoost = "AutoRollBoost";

        // Common 외 등급 등장 가중치 × Value
        public const string RareWeightMult = "RareWeightMult";

        // 선물 상자 필요 개수 × Ratio, 선물 상자 선택지 Count개
        public const string GiftBoost = "GiftBoost";

        // 증강 필요 누적 골드 증가율을 Value로 바꾼다
        public const string AugmentThresholdGrowth = "AugmentThresholdGrowth";

        public static readonly string[] All =
        {
            EveryNthRollGoldMult, ChanceRollGoldMult, DoubleUpChain, TopComboMult, AllFacesComboMult, FaceFlip,
            RandomDiceGoldMult, RouletteFaceGoldMult, WildFace, MilestoneBonus, DicePriceMult, IdleGoldInterest,
            AutoRollBoost, RareWeightMult, GiftBoost, AugmentThresholdGrowth,
        };
    }
}
