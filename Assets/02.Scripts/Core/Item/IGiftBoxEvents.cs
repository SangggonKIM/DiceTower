using System;
using System.Collections.Generic;

namespace Game.Core
{
    public interface IGiftBoxEvents
    {
        // 선물 상자로 포장된 통 안 주사위 번호(DiceLineup 순서). 아직 통에 들어오지 않은 번호도 있을 수 있다.
        IReadOnlyList<int> WrappedDieIndices { get; }

        event Action OnWrappedDiceChanged;

        // 포장된 주사위가 정착해 상자가 열렸을 때(주사위 번호).
        event Action<int> OnGiftOpened;
    }
}
