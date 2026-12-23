using System;

namespace Game.UI
{
    public interface IAugmentChoiceEvents
    {
        // 닫혀 있던 선택창이 열릴 때. 이어서 고르느라 선택지만 바뀔 때는 부르지 않는다.
        event Action OnOpened;
    }
}
