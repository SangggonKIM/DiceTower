using Game.Data;

namespace Game.Core
{
    // 새 아이템 효과는 IItemEffect 구현을 추가하고 생성자에 한 줄 등록한다.
    public sealed class ItemEffectRegistry : TableEffectRegistry<IItemEffect>
    {
        public ItemEffectRegistry()
        {
            Register(ItemEffects.EveryNthRollGoldMult, new ItemRowEffect((item, modifiers) => modifiers.EveryNthRollGold = item));
            Register(ItemEffects.ChanceRollGoldMult, new ItemRowEffect((item, modifiers) => modifiers.ChanceRollGold = item));
            Register(ItemEffects.DoubleUpChain, new ItemRowEffect((item, modifiers) => modifiers.DoubleUp = item));
            Register(ItemEffects.TopComboMult, new ItemRowEffect((item, modifiers) => modifiers.TopCombo = item));
            Register(ItemEffects.AllFacesComboMult, new ItemRowEffect((item, modifiers) => modifiers.AllFacesCombo = item));
            Register(ItemEffects.FaceFlip, new ItemRowEffect((item, modifiers) => modifiers.FaceFlip = item));
            Register(ItemEffects.RandomDiceGoldMult, new ItemRowEffect((item, modifiers) => modifiers.RandomDiceGold = item));
            Register(ItemEffects.RouletteFaceGoldMult, new ItemRowEffect((item, modifiers) => modifiers.RouletteFaceGold = item));
            Register(ItemEffects.WildFace, new ItemRowEffect((item, modifiers) => modifiers.WildFace = item));
            Register(ItemEffects.AutoRollBoost, new ItemRowEffect((item, modifiers) => modifiers.AutoRollBoost = item));
            Register(ItemEffects.IdleGoldInterest, new ItemRowEffect((item, modifiers) => modifiers.IdleGoldInterest = item));
            Register(ItemEffects.MilestoneBonus, new MilestoneBonusItemEffect());
            Register(ItemEffects.DicePriceMult, new ItemRowEffect((item, modifiers) => modifiers.DicePriceMultiplier *= item.Value));
            Register(ItemEffects.RareWeightMult, new ItemRowEffect((item, modifiers) => modifiers.RareWeightMultiplier *= item.Value));
            Register(ItemEffects.GiftBoost, new GiftBoostItemEffect());
            Register(ItemEffects.AugmentThresholdGrowth, new ItemRowEffect((item, modifiers) => modifiers.AugmentThresholdGrowth = item.Value));
        }

        public IItemEffect FindEffect(ItemRow item)
        {
            return FindRegisteredEffect(item.Effect, item.Id);
        }
    }
}
