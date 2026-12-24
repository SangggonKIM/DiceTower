namespace Game.Common
{
    public interface ISfxPlayer
    {
        void PlaySfx(SfxData sfx);

        void PlaySfx(SfxData sfx, SfxShape shape);

        void PlaySfx(SfxData sfx, SfxShape shape, SfxSpan span);

        // 나고 있는 이 소리를 잡음 없이 짧게 줄여 끈다. 뒤에 남은 타격이 화면 없이 들리지 않게 연출을 건너뛸 때 부른다.
        void StopSfx(SfxData sfx);

        void StopSfx(SfxData sfx, float fadeSeconds);
    }
}
