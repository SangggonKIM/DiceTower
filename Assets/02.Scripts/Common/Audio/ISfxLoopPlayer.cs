namespace Game.Common
{
    // 멈출 때까지 이어지는 효과음. 한 번에 하나만 난다.
    public interface ISfxLoopPlayer
    {
        // 같은 소리가 이미 이어지고 있으면 처음부터 다시 시작하지 않는다.
        void PlaySfxLoop(SfxData sfx);

        void ShapeSfxLoop(SfxShape shape);

        void StopSfxLoop();
    }
}
