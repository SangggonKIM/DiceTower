using System;

namespace Game.Ingame
{
    public interface IDiceTub
    {
        int DieCount { get; }

        event Action<int> OnDieSettled;

        event Action OnAllSettled;

        event Action<int> OnDieTossedAgain;

        void SetDieCount(int dieCount, DiceArrival arrival);

        void StartShake();

        // 흔들기 충전. 게이지(SetShakeGauge)가 오를수록 주사위가 더 많이, 더 세게 튄다.
        void StartChargeShake();

        void SetShakeGauge(float gauge);

        void StopShake();

        void Toss(float tossPower);

        // 정착한 주사위 하나만 잠깐 멈췄다가 다시 던진다. 이 주사위가 다시 정착해야 전부 정착한 것으로 본다.
        void TossDieAgain(int dieIndex);

        void ForceSettleAll();
    }
}
