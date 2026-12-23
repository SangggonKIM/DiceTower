using System;
using Game.Data;

namespace Game.UI
{
    // 점수 연출에서 점수가 붙는 순간들. 순서: 시작 → 스텝마다 → 최종값 → 동전 도착.
    public interface IRollScoreEvents
    {
        event Action OnScoreStarted;

        // 이번 굴림에서 몇 번째 스텝인지(0부터).
        event Action<int> OnScoreStepShown;

        // 족보 줄이 펼쳐진 스텝에서, 그 족보의 연출 단계.
        event Action<ComboTier> OnComboLineShown;

        // 목표 점수를 처음 넘긴 굴림이면 true.
        event Action<bool> OnFinalGoldShown;

        // (도착한 동전 수, 전체 동전 수)
        event Action<int, int> OnCoinArrived;
    }
}
