using System.Collections.Generic;
using Game.Data;

namespace Game.Outgame.Item
{
    // 선물 상자 하나에서 나온 아이템 후보(보통 1개, TREASURE HUNTER면 2개).
    public sealed class ItemReward
    {
        public ItemReward(IReadOnlyList<ItemRow> choices, IReadOnlyList<bool> isNewByChoice)
        {
            Choices = choices;
            IsNewByChoice = isNewByChoice;
        }

        public IReadOnlyList<ItemRow> Choices { get; }

        // 도감에 처음 등록되는 아이템인지(NEW! 도장).
        public IReadOnlyList<bool> IsNewByChoice { get; }
    }
}
