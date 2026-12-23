using Game.Data;

namespace Game.Core
{
    // 새 증강 효과는 생성자에 한 줄 추가한다.
    public sealed class AugmentEffectRegistry : TableEffectRegistry<IAugmentEffect>
    {
        public AugmentEffectRegistry()
        {
            Register(AugmentEffects.OddFaceGoldMult, new OddFaceGoldAugmentEffect());
            Register(AugmentEffects.EvenFaceGoldMult, new EvenFaceGoldAugmentEffect());
            Register(AugmentEffects.ComboMult, new ComboBonusAugmentEffect());
            Register(AugmentEffects.DiceGoldMult, new DiceGoldAugmentEffect());
            Register(AugmentEffects.LuckySix, new LuckySixAugmentEffect());
        }

        public IAugmentEffect FindEffect(AugmentRow augment)
        {
            return FindRegisteredEffect(augment.Effect, augment.Id);
        }
    }
}
