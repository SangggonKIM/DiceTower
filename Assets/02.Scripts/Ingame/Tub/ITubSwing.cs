using System;

namespace Game.Ingame
{
    // 뚜껑을 닫은 통이 좌우로 스윙하는 상태. 물리는 기울기로 주사위를 쏠리게 하고, 연출은 끝에 닿는 순간을 듣는다.
    public interface ITubSwing
    {
        bool IsSwinging { get; }

        // -1(왼쪽 끝) ~ 1(오른쪽 끝)
        float Lean { get; }

        event Action<TubSwingTurn> OnSwingTurned;

        // 토스하며 들어 올린 통이 다시 바닥에 닿은 순간.
        event Action OnTossLanded;
    }
}
