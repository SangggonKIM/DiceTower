using System;

namespace Game.Ingame
{
    public interface IPerfectCatchEvents
    {
        // 주사위 번호, 창 길이(초)
        event Action<int, float> OnWindowOpened;

        // 주사위 번호, 이번 굴림 연속 성공 수
        event Action<int, int> OnDieCaught;

        // 주사위 번호, Early 또는 Late
        event Action<int, PerfectCatchResult> OnCatchMissed;

        // 새 굴림이 시작돼 지난 굴림의 표시를 지운다.
        event Action OnCatchesReset;
    }
}
