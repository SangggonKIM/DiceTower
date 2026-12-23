using Game.Data;

namespace Game.Core
{
    public interface IItemEffect
    {
        void Apply(ItemRow item, ItemModifiers modifiers);
    }
}
