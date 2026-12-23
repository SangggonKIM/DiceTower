using System;

namespace Game.Ingame
{
    public interface IDiceTubSimulation : IDisposable
    {
        // 배속이면 한 프레임에 더 많은 고정 스텝이 필요하므로 실제 시간도 받는다.
        void Step(float gameDeltaTime, float realDeltaTime);
    }
}
