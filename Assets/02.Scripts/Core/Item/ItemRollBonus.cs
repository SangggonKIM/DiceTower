using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 한 굴림 동안 아이템이 정한 값. 토스할 때 정하는 것(룰렛 눈, SUPERSTAR, LUCKY 7, AUTO LEVER)과 끝날 때 정하는 것(DOUBLE UP)이 있다.
    public sealed class ItemRollBonus
    {
        public const int NoRouletteFace = 0;

        private readonly List<ItemTrigger> _rollTriggers = new List<ItemTrigger>();

        public ItemRollBonus(ItemModifiers items)
        {
            Items = items;
        }

        // 이번 굴림에 적용된 아이템 효과(연출이 배율 값을 보여 줄 때 쓴다).
        public ItemModifiers Items { get; }

        public int RouletteFace { get; set; } = NoRouletteFace;

        public double RollMultiplier { get; private set; } = 1;

        public IReadOnlyList<ItemTrigger> RollTriggers
        {
            get { return _rollTriggers; }
        }

        public void AddRollMultiplier(ItemRow item, double multiplier)
        {
            RollMultiplier *= multiplier;
            _rollTriggers.Add(new ItemTrigger(item, multiplier));
        }
    }
}
