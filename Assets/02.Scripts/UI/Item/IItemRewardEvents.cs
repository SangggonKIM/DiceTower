using System;

namespace Game.UI
{
    public interface IItemRewardEvents
    {
        // 새 획득 카드가 펼쳐질 때. 상자를 여러 개 열었으면 상자마다 부른다.
        event Action OnRewardShown;
    }
}
