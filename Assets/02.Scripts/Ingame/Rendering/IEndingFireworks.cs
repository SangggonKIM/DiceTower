namespace Game.Ingame
{
    public interface IEndingFireworks
    {
        // 폭죽 연출을 시작하고, 클리어 패널을 띄울 때까지 기다릴 시간(초)을 돌려준다.
        float PlayEndingFireworks();

        void RestoreLaunchedDice();
    }
}
