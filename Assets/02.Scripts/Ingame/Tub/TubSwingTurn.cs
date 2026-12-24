namespace Game.Ingame
{
    // 스윙이 한쪽 끝에 닿아 방향을 바꾸는 순간.
    public readonly struct TubSwingTurn
    {
        public TubSwingTurn(int side, float strength)
        {
            Side = side;
            Strength = strength;
        }

        // -1이면 왼쪽, 1이면 오른쪽 끝.
        public int Side { get; }

        // 0(약함) ~ 1(가장 셈)
        public float Strength { get; }
    }
}
