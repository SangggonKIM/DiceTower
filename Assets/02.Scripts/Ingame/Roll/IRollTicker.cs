using System;

namespace Game.Ingame
{
    public interface IRollTicker : IDisposable
    {
        void Tick(float deltaTime);
    }
}
