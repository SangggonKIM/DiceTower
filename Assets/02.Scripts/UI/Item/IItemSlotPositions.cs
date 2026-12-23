using Game.Data;
using UnityEngine;

namespace Game.UI
{
    public interface IItemSlotPositions
    {
        bool TryFindSlotPosition(ItemRow item, out Vector3 position);
    }
}
