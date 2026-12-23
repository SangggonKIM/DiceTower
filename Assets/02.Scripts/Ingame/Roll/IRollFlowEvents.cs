using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    public interface IRollFlowEvents
    {
        event Action<RollPhase> OnPhaseChanged;

        RollPhase Phase { get; }

        // 통 안 주사위 순서(인덱스)와 같은 순서의 주사위 종류 목록.
        event Action<IReadOnlyList<DiceRow>> OnDiceLineupChanged;

        event Action<int, RolledDie> OnDieRevealed;

        // 정착 효과(Explosive)로 다른 주사위의 눈이 올랐을 때.
        event Action<DieFaceChange> OnDieFaceRaised;

        // Genesis 승급(통이 꽉 찼을 때)으로 이 자리 주사위가 한 등급 올랐을 때.
        event Action<int, DiceRow> OnDieRankedUp;
    }
}
