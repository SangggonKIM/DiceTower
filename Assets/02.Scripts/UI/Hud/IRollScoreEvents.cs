using System;

namespace Game.UI
{
    // 점수 연출에서 점수가 붙는 순간들. 순서: 시작 → 주사위마다 → 보너스 줄마다 → 최종값 → 동전 도착.
    public interface IRollScoreEvents
    {
        event Action OnScoreStarted;

        // 이번 굴림에서 몇 번째 주사위 스텝인지(0부터).
        event Action<int> OnDiceStepShown;

        // (몇 번째 보너스 줄인지(0부터), 그 보너스, 다음 줄이나 최종값이 나올 때까지의 시간)
        event Action<int, ScoreBonus, float> OnBonusShown;

        // 목표 점수를 처음 넘긴 굴림이면 true.
        event Action<bool> OnFinalGoldShown;

        // (도착한 동전 수, 전체 동전 수)
        event Action<int, int> OnCoinArrived;
    }
}
