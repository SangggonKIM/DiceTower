using Game.Data;

namespace Game.Core
{
    // 보유 아이템을 합친 결과. 아이템은 중첩되지 않아서 효과마다 그 효과를 낸 행 하나만 둔다(없으면 null).
    // 행의 어느 칸을 어떻게 읽는지는 ItemEffects 상수의 주석을 따른다.
    public sealed class ItemModifiers
    {
        private const double NoMultiplier = 1;
        private const int SingleGiftChoice = 1;

        public ItemRow EveryNthRollGold { get; set; }

        public ItemRow ChanceRollGold { get; set; }

        public ItemRow DoubleUp { get; set; }

        public ItemRow TopCombo { get; set; }

        public ItemRow AllFacesCombo { get; set; }

        public ItemRow FaceFlip { get; set; }

        public ItemRow RandomDiceGold { get; set; }

        public ItemRow RouletteFaceGold { get; set; }

        public ItemRow WildFace { get; set; }

        public ItemRow AutoRollBoost { get; set; }

        public ItemRow IdleGoldInterest { get; set; }

        public ItemRow MilestoneBonusSource { get; set; }

        public double MilestoneBonus { get; set; }

        public double DicePriceMultiplier { get; set; } = NoMultiplier;

        public double RareWeightMultiplier { get; set; } = NoMultiplier;

        public double GiftThresholdMultiplier { get; set; } = NoMultiplier;

        public int GiftChoiceCount { get; set; } = SingleGiftChoice;

        // 0이면 AugmentTable.ThresholdGrowth 그대로.
        public double AugmentThresholdGrowth { get; set; }
    }
}
