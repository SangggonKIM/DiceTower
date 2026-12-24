namespace Game.UI
{
    // 이번 굴림 골드가 총 재화로 옮겨 가는 한 번의 정산.
    public readonly struct Payout
    {
        public Payout(double gold, float intensity, float seconds)
        {
            Gold = gold;
            Intensity = intensity;
            Seconds = seconds;
        }

        public double Gold { get; }

        // 번 골드가 목표에 얼마나 가까운지(0~1). 클수록 연출이 커진다.
        public float Intensity { get; }

        public float Seconds { get; }
    }
}
