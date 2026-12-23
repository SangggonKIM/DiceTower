namespace Game.Core
{
    // 기획서 7절: 최종 실제 눈(1~6)만큼 공짜 주사위. PIP+는 개수에 영향 없다.
    public sealed class GenesisDiceEffect : DiceEffect
    {
        public override void ApplyOnRollComplete(RolledDie rolledDie, DiceRewardTally tally)
        {
            tally.AddGenesisGain(rolledDie.Face);
        }
    }
}
