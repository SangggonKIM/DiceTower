namespace Game.Ingame
{
    // 폭죽을 시작한 때부터 잰 시각(초).
    public readonly struct EndingFireworkTimes
    {
        public EndingFireworkTimes(float lightsOutSeconds, float panelSeconds)
        {
            LightsOutSeconds = lightsOutSeconds;
            PanelSeconds = panelSeconds;
        }

        // 마지막 큰 폭죽을 앞두고 화면이 어두워지는 때
        public float LightsOutSeconds { get; }

        public float PanelSeconds { get; }
    }
}
