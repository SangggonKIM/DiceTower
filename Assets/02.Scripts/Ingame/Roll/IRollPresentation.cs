namespace Game.Ingame
{
    // 점수·정산 연출. 연출이 끝날 때까지 RollFlow는 SCORING에 머물고 IDLE로 가지 않는다.
    public interface IRollPresentation
    {
        bool IsPresenting { get; }
    }
}
