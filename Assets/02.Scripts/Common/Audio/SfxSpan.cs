namespace Game.Common
{
    // 클립에서 실제로 들려줄 구간(클립 시작 기준 초). 앞을 건너뛰거나, 뒤를 빠르게 줄여 일찍 끝낸다.
    public readonly struct SfxSpan
    {
        public static readonly SfxSpan Whole = new SfxSpan(0f, float.PositiveInfinity, float.PositiveInfinity);

        public SfxSpan(float startSeconds, float fadeStartSeconds, float endSeconds)
        {
            StartSeconds = startSeconds;
            FadeStartSeconds = fadeStartSeconds;
            EndSeconds = endSeconds;
        }

        public float StartSeconds { get; }

        public float FadeStartSeconds { get; }

        public float EndSeconds { get; }

        public bool IsEndingEarly
        {
            get { return !float.IsPositiveInfinity(EndSeconds); }
        }

        public static SfxSpan From(float startSeconds)
        {
            return new SfxSpan(startSeconds, float.PositiveInfinity, float.PositiveInfinity);
        }
    }
}
