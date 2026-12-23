using System;

namespace Game.Ingame
{
    public interface IDiceTub
    {
        int DieCount { get; }

        event Action<int> OnDieSettled;

        event Action OnAllSettled;

        void SetDieCount(int dieCount);

        void StartShake();

        void StopShake();

        void Toss(float tossPower);

        void ForceSettleAll();
    }
}
