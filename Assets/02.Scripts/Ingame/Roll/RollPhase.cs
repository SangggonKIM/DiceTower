namespace Game.Ingame
{
    // 기획서 4절 상태 머신. TOSSING은 토스 순간 바로 SETTLING으로 넘어가므로 따로 두지 않는다.
    public enum RollPhase
    {
        Idle,
        Charging,
        Shaking,
        Settling,
        Scoring,
    }
}
