namespace Game.Common
{
    // 이어지는 소리 하나를 가리킨다. 그 소리가 멈추고 자리가 다른 소리에 넘어가면 이 손잡이로는 아무것도 바꿀 수 없다.
    public readonly struct SfxLoopHandle
    {
        public static readonly SfxLoopHandle None = default;

        public SfxLoopHandle(int voice, long startOrder)
        {
            Voice = voice;
            StartOrder = startOrder;
        }

        public int Voice { get; }

        // 1부터 센다. 0이면 아무 소리도 가리키지 않는다.
        public long StartOrder { get; }
    }
}
