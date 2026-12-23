using System;

namespace Game.Ingame
{
    public interface IDiceTub
    {
        int DieCount { get; }

        event Action<int> OnDieSettled;

        event Action OnAllSettled;

        void SetDieCount(int dieCount, DiceArrival arrival);

        void StartShake();

        // 흔들기 충전. 게이지(SetShakeGauge)가 오를수록 주사위가 더 많이, 더 세게 튄다.
        void StartChargeShake();

        void SetShakeGauge(float gauge);

        void StopShake();

        void Toss(float tossPower);

        void ForceSettleAll();
    }
}
