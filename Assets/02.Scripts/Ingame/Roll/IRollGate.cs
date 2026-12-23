namespace Game.Ingame
{
    // 굴림을 잠시 막아야 하는 화면(예: 증강 선택창)이 구현한다. 자동 굴림도 같은 입구로 들어와서 함께 막힌다.
    public interface IRollGate
    {
        bool IsRollBlocked { get; }
    }
}
