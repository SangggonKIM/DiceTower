using System;
using Game.Ingame;

namespace Game.UI
{
    // 엔딩 화면이 떠 있는 동안(IsRollBlocked) 다른 팝업·HUD는 숨기거나 기다렸다가 닫힌 뒤에 연다.
    public interface IEndingScreen : IRollGate
    {
        event Action OnEndingOpened;

        event Action OnEndingClosed;
    }
}
