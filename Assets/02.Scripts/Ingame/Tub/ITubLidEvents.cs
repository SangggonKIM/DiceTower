using System;

namespace Game.Ingame
{
    public interface ITubLidEvents
    {
        // 떨어진 뚜껑이 통에 닿은 순간.
        event Action OnLidClosed;
    }
}
