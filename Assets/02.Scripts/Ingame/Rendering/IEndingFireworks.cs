namespace Game.Ingame
{
    public interface IEndingFireworks
    {
        // 폭죽 연출을 시작하고, 배너와 클리어 패널이 맞출 시각을 돌려준다.
        EndingFireworkTimes PlayEndingFireworks();

        void RestoreLaunchedDice();
    }
}
