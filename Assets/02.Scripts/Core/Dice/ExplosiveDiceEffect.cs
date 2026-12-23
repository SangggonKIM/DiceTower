using Game.Data;

namespace Game.Core
{
    // 기획서 7절: 정착 시 가장 가까운 주사위 EffectTargetCount개의 눈 + EffectValue (최대 6).
    public sealed class ExplosiveDiceEffect : DiceEffect
    {
        public override int CountSettleTargets(DiceRow dice)
        {
            return dice.EffectTargetCount;
        }

        public override void ApplyOnSettle(DiceSettleContext context)
        {
            int raiseAmount = (int)context.SourceDie.Dice.EffectValue;
            foreach (int targetIndex in context.TargetIndices)
            {
                context.RaiseFace(targetIndex, raiseAmount);
            }
        }
    }
}
