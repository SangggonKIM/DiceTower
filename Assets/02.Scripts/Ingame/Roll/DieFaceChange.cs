using Game.Core;

namespace Game.Ingame
{
    public readonly struct DieFaceChange
    {
        public DieFaceChange(int dieIndex, RolledDie rolledDie, int raisedAmount, bool isRevealed)
        {
            DieIndex = dieIndex;
            RolledDie = rolledDie;
            RaisedAmount = raisedAmount;
            IsRevealed = isRevealed;
        }

        public int DieIndex { get; }

        public RolledDie RolledDie { get; }

        public int RaisedAmount { get; }

        // false면 아직 눈이 공개되지 않은 주사위라, 공개될 때 바뀐 눈으로 보인다.
        public bool IsRevealed { get; }
    }
}
