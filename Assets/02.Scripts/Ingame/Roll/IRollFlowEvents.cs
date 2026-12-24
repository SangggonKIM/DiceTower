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

        // LUCKY SIX: 처음 멈춘 눈이 6이라 이 주사위만 한 번 더 굴린다. 다시 나온 눈은 OnDieRevealed로 알린다.
        event Action<int, RolledDie> OnLuckySixLanded;

        event Action<int> OnLuckySixTossed;

        // 정착 효과(Explosive)로 다른 주사위의 눈이 올랐을 때.
        event Action<DieFaceChange> OnDieFaceRaised;

        // Genesis 승급(통이 꽉 찼을 때)으로 이 자리 주사위가 한 등급 올랐을 때.
        event Action<int, DiceRow> OnDieRankedUp;
    }
}
