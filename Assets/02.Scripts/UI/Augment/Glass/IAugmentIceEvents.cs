using System;

namespace Game.UI
{
    // 저장된 얼음을 되살릴 때는 알리지 않는다.
    public interface IAugmentIceEvents
    {
        event Action OnIceSplashed;

        event Action OnIceHitFloor;

        // 화면에 보인 중첩 수.
        event Action<int> OnIceStacked;
    }
}
