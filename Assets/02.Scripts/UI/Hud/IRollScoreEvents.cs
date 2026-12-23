using System;

namespace Game.UI
{
    // 점수 연출에서 점수가 붙는 순간들. 순서: 시작 → 점 도착 → 내역 줄 → 최종값 → 동전 도착.
    public interface IRollScoreEvents
    {
        event Action OnScoreStarted;

        // (도착한 점 수, 전체 점 수)
        event Action<int, int> OnPipArrived;

        event Action<BreakdownLine> OnLineShown;

        event Action OnFinalGoldShown;

        // (도착한 동전 수, 전체 동전 수)
        event Action<int, int> OnCoinArrived;
    }
}
