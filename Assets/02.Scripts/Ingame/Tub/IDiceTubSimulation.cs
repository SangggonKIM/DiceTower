using System;

namespace Game.Ingame
{
    public interface IDiceTubSimulation : IDisposable
    {
        void Step(float deltaTime);
    }
}
