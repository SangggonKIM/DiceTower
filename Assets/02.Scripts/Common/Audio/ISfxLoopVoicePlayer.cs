namespace Game.Common
{
    // 여러 개가 함께 이어질 수 있는 효과음. 시작할 때 받은 손잡이로 그 소리만 바꾸고 멈춘다.
    public interface ISfxLoopVoicePlayer
    {
        SfxLoopHandle StartSfxLoop(SfxData sfx, SfxShape shape);

        void ShapeSfxLoop(SfxLoopHandle loop, SfxShape shape);

        void StopSfxLoop(SfxLoopHandle loop, float fadeSeconds);
    }
}
