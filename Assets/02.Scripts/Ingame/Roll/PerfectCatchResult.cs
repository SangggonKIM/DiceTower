namespace Game.Ingame
{
    public enum PerfectCatchResult
    {
        // 굴리는 중이 아니거나, 이미 잡았거나, 훑는 중에 창 밖의 주사위를 지나간 경우.
        Ignored,
        Perfect,
        Early,
        Late,
    }
}
