namespace Game.Common
{
    // 배속(SPEED). 히트스톱이 끝나면 이 배율로 돌아간다.
    public interface IGameSpeed
    {
        void SetGameTimeScale(float timeScale);
    }
}
