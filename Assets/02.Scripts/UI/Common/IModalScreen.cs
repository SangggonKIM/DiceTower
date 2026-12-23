using System;
using Game.Ingame;

namespace Game.UI
{
    // 굴림을 막는 전체 화면 팝업. 순위가 낮은 팝업은 이것이 열려 있으면 기다렸다가 OnClosed에서 다시 연다.
    public interface IModalScreen : IRollGate
    {
        event Action OnClosed;
    }
}
