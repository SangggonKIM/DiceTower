using System;
using Game.Core;

namespace Game.UI
{
    public interface IItemTriggerEvents
    {
        // 아이템이 효과를 낼 때마다 한 번. 던질 때 이미 알린 배율은 굴림이 끝날 때 다시 알리지 않는다.
        event Action<ItemTrigger> OnItemTriggered;
    }
}
