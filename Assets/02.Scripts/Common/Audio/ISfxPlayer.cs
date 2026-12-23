namespace Game.Common
{
    public interface ISfxPlayer
    {
        void PlaySfx(SfxData sfx);

        void PlaySfx(SfxData sfx, SfxShape shape);
    }
}
