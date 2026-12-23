using Game.Data;

namespace Game.Core
{
    // 중첩 불가 증강이라 stackCount와 관계없이 적립 점수는 Value 하나다.
    public sealed class LuckySixAugmentEffect : IAugmentEffect
    {
        public void Apply(AugmentRow augment, int stackCount, AugmentModifiers modifiers)
        {
            modifiers.LuckySixBonusPoints = augment.Value;
        }
    }
}
