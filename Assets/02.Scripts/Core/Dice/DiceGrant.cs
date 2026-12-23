using System.Collections.Generic;

namespace Game.Core
{
    public sealed class DiceGrant
    {
        public static readonly DiceGrant Empty = new DiceGrant(new List<string>(), new List<DicePromotion>());

        public DiceGrant(IReadOnlyList<string> addedDiceIds, IReadOnlyList<DicePromotion> promotions)
        {
            AddedDiceIds = addedDiceIds;
            Promotions = promotions;
        }

        public IReadOnlyList<string> AddedDiceIds { get; }

        public IReadOnlyList<DicePromotion> Promotions { get; }

        public bool IsEmpty
        {
            get { return AddedDiceIds.Count == 0 && Promotions.Count == 0; }
        }
    }
}
