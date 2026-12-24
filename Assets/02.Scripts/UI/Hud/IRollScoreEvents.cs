using System;

namespace Game.UI
{
    // 점수 연출에서 점수가 붙는 순간들. 순서: 주사위마다 → 보너스 줄마다 → 최종값.
    public interface IRollScoreEvents
    {
        // (몇 번째 주사위 스텝인지(0부터), 이번 굴림의 주사위 스텝 수)
        event Action<int, int> OnDiceStepShown;

        // (몇 번째 보너스 줄인지(0부터), 그 보너스, 다음 줄이나 최종값이 나올 때까지의 시간)
        event Action<int, ScoreBonus, float> OnBonusShown;

        // 목표 점수를 처음 넘긴 굴림이면 true.
        event Action<bool> OnFinalGoldShown;
    }
}
