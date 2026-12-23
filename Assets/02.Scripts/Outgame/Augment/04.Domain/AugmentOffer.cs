using System.Collections.Generic;
using Game.Data;

namespace Game.Outgame.Augment
{
    public sealed class AugmentOffer
    {
        public AugmentOffer(IReadOnlyList<AugmentRow> choices)
        {
            Choices = choices;
        }

        public IReadOnlyList<AugmentRow> Choices { get; }
    }
}
