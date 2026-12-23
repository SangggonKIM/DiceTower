using Game.Data;

namespace Game.Core
{
    // 주사위 종류별 효과의 확장 지점. 효과마다 필요한 시점만 재정의하고, 나머지는 아무것도 하지 않는다.
    public abstract class DiceEffect
    {
        private const int NoSettleTargets = 0;

        // 정착할 때 영향을 줄 가까운 주사위 수. 0이면 ApplyOnSettle을 부르지 않는다.
        public virtual int CountSettleTargets(DiceRow dice)
        {
            return NoSettleTargets;
        }

        public virtual void ApplyOnSettle(DiceSettleContext context)
        {
        }

        public virtual void ApplyOnRollComplete(RolledDie rolledDie, DiceRewardTally tally)
        {
        }
    }
}
