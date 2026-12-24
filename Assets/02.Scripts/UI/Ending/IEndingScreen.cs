using System;

namespace Game.UI
{
    // 엔딩 화면이 떠 있는 동안(IsRollBlocked) 다른 팝업·HUD는 숨기거나 기다렸다가 닫힌 뒤에 연다.
    public interface IEndingScreen : IModalScreen
    {
        event Action OnEndingOpened;

        // 폭죽이 끝나고 클리어 통계가 뜨는 순간.
        event Action OnClearStatsShown;
    }
}
