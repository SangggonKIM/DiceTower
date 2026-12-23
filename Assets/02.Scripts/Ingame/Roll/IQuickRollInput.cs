using System;

namespace Game.Ingame
{
    public interface IQuickRollInput
    {
        RollPhase Phase { get; }

        event Action<RollPhase> OnPhaseChanged;

        // 자동 굴림은 빠른 굴림과 같지만, 자동 굴림에만 붙는 아이템(AUTO LEVER)을 위해 따로 시작한다.
        bool TryStartAutoRoll();
    }
}
