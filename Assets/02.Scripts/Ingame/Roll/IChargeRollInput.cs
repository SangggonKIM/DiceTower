using System;
using Game.Core;

namespace Game.Ingame
{
    // ROLL 버튼·SPACE를 누르면 충전을 시작하고, 떼면 게이지 등급으로 토스한다. 짧게 누르면 빠른 굴림이 된다.
    public interface IChargeRollInput
    {
        RollPhase Phase { get; }

        double ChargeGaugeValue { get; }

        event Action<RollPhase> OnPhaseChanged;

        event Action<RollShake> OnShakeGraded;

        bool TryBeginCharge();

        void ReleaseCharge();
    }
}
