using System;

namespace Game.Ingame
{
    // 좌우 골드 패널 밑의 덮개와 그 사이로 떨어지는 주사위. 덮개가 열려 있는 동안은 굴릴 수 없다(LOAD).
    public interface IDiceTubEntrance
    {
        bool IsEntranceOpen { get; }

        bool IsFreeDiceEntering { get; }

        event Action<bool> OnEntranceOpenChanged;

        event Action<DiceArrival> OnDropStarted;

        // 공짜 주사위의 첫 묶음이 바닥이나 쌓인 주사위에 처음 닿은 순간. 둘째 묶음이 있으면 true.
        event Action<bool> OnFreeDiceLanded;

        // 떨어지던 주사위가 통 안으로 들어온 순간.
        event Action<int> OnDieEntered;
    }
}
