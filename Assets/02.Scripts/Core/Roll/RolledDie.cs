using Game.Data;

namespace Game.Core
{
    public readonly struct RolledDie
    {
        public RolledDie(DiceRow dice, int face)
        {
            Dice = dice;
            Face = face;
        }

        public DiceRow Dice { get; }

        public int Face { get; }
    }
}
