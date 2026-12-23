namespace Game.Core
{
    // 굴림이 끝날 때 주사위 효과들이 모으는 보상.
    public sealed class DiceRewardTally
    {
        public int GenesisGainCount { get; private set; }

        public void AddGenesisGain(int diceCount)
        {
            GenesisGainCount += diceCount;
        }
    }
}
