using System;

namespace Game.Ingame
{
    // 좌우 입구 덮개와 슈트로 들어오는 주사위. 덮개가 열려 있는 동안은 굴릴 수 없다(LOAD).
    public interface IDiceTubEntrance
    {
        bool IsEntranceOpen { get; }

        event Action<bool> OnEntranceOpenChanged;

        // 슈트를 다 내려와 통 안으로 들어온 순간.
        event Action<int> OnDieEntered;
    }
}
