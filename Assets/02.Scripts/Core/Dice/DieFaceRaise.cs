namespace Game.Core
{
    public readonly struct DieFaceRaise
    {
        public DieFaceRaise(int dieIndex, int raisedAmount)
        {
            DieIndex = dieIndex;
            RaisedAmount = raisedAmount;
        }

        public int DieIndex { get; }

        public int RaisedAmount { get; }
    }
}
