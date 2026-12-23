namespace Game.Core
{
    // 기획서 14절 클리어 화면 통계.
    public sealed class ClearSummary
    {
        public ClearSummary(double playTimeSeconds, int rollCount, double bestRollGold, int diceCount, double totalEarnedGold)
        {
            PlayTimeSeconds = playTimeSeconds;
            RollCount = rollCount;
            BestRollGold = bestRollGold;
            DiceCount = diceCount;
            TotalEarnedGold = totalEarnedGold;
        }

        public double PlayTimeSeconds { get; }

        public int RollCount { get; }

        public double BestRollGold { get; }

        public int DiceCount { get; }

        public double TotalEarnedGold { get; }

        public static ClearSummary FromState(GameState state)
        {
            return new ClearSummary(state.PlayTimeSeconds, state.RollCount, state.BestRollGold, state.TotalDiceCount, state.TotalEarnedGold);
        }
    }
}
