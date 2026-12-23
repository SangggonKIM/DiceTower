using Game.Data;

namespace Game.Core
{
    // 이번 굴림에서 발동한 아이템. RollMultiplier가 1보다 크면 굴림 전체 골드에 곱해진 배율이다(내역 ITEM 줄).
    public readonly struct ItemTrigger
    {
        private const double NoRollMultiplier = 1;

        public ItemTrigger(ItemRow item, double rollMultiplier = NoRollMultiplier)
        {
            Item = item;
            RollMultiplier = rollMultiplier;
        }

        public ItemRow Item { get; }

        public double RollMultiplier { get; }

        public bool IsRollMultiplier
        {
            get { return RollMultiplier > NoRollMultiplier; }
        }
    }
}
