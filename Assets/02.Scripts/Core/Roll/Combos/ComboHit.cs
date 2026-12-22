using Game.Data;

namespace Game.Core
{
    public readonly struct ComboHit
    {
        public ComboHit(ComboRow combo, int hitCount, double bonus)
        {
            Combo = combo;
            HitCount = hitCount;
            Bonus = bonus;
        }

        public ComboRow Combo { get; }

        // Pair처럼 그룹마다 따로 달성되는 족보는 2 이상이 된다.
        public int HitCount { get; }

        public double Bonus { get; }

        public bool IsHit
        {
            get { return HitCount > 0; }
        }

        public static ComboHit Miss(ComboRow combo)
        {
            return new ComboHit(combo, 0, 0);
        }
    }
}
