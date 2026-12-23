namespace Game.Outgame.Item
{
    // 획득 카드에서 고른 것. 아이템을 포기하면 ChoiceIndex = Discard, 빈 칸에 넣으면 ReplacedSlot = NoSlot.
    public readonly struct ItemClaim
    {
        public const int Discard = -1;
        public const int NoSlot = -1;

        public ItemClaim(int choiceIndex, int replacedSlot)
        {
            ChoiceIndex = choiceIndex;
            ReplacedSlot = replacedSlot;
        }

        public int ChoiceIndex { get; }

        public int ReplacedSlot { get; }

        public bool IsDiscard
        {
            get { return ChoiceIndex == Discard; }
        }
    }
}
