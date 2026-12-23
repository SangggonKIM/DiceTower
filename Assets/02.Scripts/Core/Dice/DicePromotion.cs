namespace Game.Core
{
    public readonly struct DicePromotion
    {
        public DicePromotion(string fromDiceId, string toDiceId)
        {
            FromDiceId = fromDiceId;
            ToDiceId = toDiceId;
        }

        public string FromDiceId { get; }

        public string ToDiceId { get; }
    }
}
