namespace Game.Ingame
{
    // 보유 주사위가 승급하면 데이터는 바로 바뀌지만, 화면에서는 빔이 뜬 뒤에 모습이 바뀐다.
    public interface IRankUpLook
    {
        void HoldPreviousLook(int dieIndex);

        void ShowCurrentLook(int dieIndex);
    }
}
