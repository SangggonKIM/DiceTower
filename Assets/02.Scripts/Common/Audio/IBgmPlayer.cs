namespace Game.Common
{
    public interface IBgmPlayer
    {
        // 인트로가 있으면 인트로를 한 번 재생하고 루프로 넘어간다.
        void PlayBgm(BgmData bgm);

        // 인트로를 건너뛰고 루프부터 재생한다.
        void PlayBgmLoop(BgmData bgm);

        void StopBgm();
    }
}
