using Game.Data;

namespace Game.Core
{
    public interface IAugmentEffect
    {
        // stackCount = 같은 증강을 고른 횟수(1 이상). 중첩 효과는 Value^stackCount로 곱한다.
        void Apply(AugmentRow augment, int stackCount, AugmentModifiers modifiers);
    }
}
