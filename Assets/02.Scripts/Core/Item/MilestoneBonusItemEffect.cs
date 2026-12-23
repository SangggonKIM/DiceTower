using Game.Data;

namespace Game.Core
{
    public sealed class MilestoneBonusItemEffect : IItemEffect
    {
        public void Apply(ItemRow item, ItemModifiers modifiers)
        {
            modifiers.MilestoneBonus += item.Value;
            modifiers.MilestoneBonusSource = item;
        }
    }
}
