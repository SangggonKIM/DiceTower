namespace Game.Outgame.Augment
{
    public readonly struct AugmentProgress
    {
        public AugmentProgress(int ownedCount, int pendingPickCount, double earnedGold, double nextThreshold, double progressRatio)
        {
            OwnedCount = ownedCount;
            PendingPickCount = pendingPickCount;
            EarnedGold = earnedGold;
            NextThreshold = nextThreshold;
            ProgressRatio = progressRatio;
        }

        public int OwnedCount { get; }

        // 누적 골드 기준은 넘었지만 아직 고르지 않은 증강 수.
        public int PendingPickCount { get; }

        // 지금까지 번 골드의 합. 써도 줄지 않는다.
        public double EarnedGold { get; }

        public double NextThreshold { get; }

        // 0~1. 이전 기준에서 다음 기준까지 로그 스케일 진행률(기획서 11절).
        public double ProgressRatio { get; }
    }
}
