using Game.Data;
using UnityEngine;

namespace Game.UI
{
    public interface IAugmentIconLookup
    {
        Sprite FindIcon(AugmentRow augment);
    }
}
