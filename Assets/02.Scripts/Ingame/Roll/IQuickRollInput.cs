using System;

namespace Game.Ingame
{
    public interface IQuickRollInput
    {
        RollPhase Phase { get; }

        event Action<RollPhase> OnPhaseChanged;

        bool TryStartQuickRoll();
    }
}
