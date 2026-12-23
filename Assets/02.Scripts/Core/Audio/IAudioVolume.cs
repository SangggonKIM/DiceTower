namespace Game.Core
{
    // 사용자 볼륨(0~1). 믹서 파라미터로만 적용하고, 곡 페이드와는 섞지 않는다.
    public interface IAudioVolume
    {
        void SetMasterVolume(float volume);

        void SetBgmVolume(float volume);

        void SetSfxVolume(float volume);
    }
}
