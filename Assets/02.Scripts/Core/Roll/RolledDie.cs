using Game.Data;

namespace Game.Core
{
    public readonly struct RolledDie
    {
        public RolledDie(DiceRow dice, int face)
            : this(dice, face, isPerfect: false)
        {
        }

        private RolledDie(DiceRow dice, int face, bool isPerfect)
        {
            Dice = dice;
            Face = face;
            IsPerfect = isPerfect;
        }

        public DiceRow Dice { get; }

        public int Face { get; }

        // 기획서 5-2: 착지 순간 클릭에 성공한 주사위. 이 주사위 골드만 PERFECT 배율을 받는다.
        public bool IsPerfect { get; }

        public RolledDie MarkPerfect()
        {
            return new RolledDie(Dice, Face, isPerfect: true);
        }
    }
}
