using Game.Data;
using UnityEngine;

namespace Game.UI
{
    public interface IItemIconLookup
    {
        Sprite FindIcon(ItemRow item);
    }
}
