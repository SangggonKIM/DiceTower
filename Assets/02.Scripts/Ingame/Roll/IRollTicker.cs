using System;

namespace Game.Ingame
{
    // gameDeltaTime은 배속·히트스톱이 반영된 시간, realDeltaTime은 실제 시간(기획서 12절: 흔들기 충전·자동 굴림 간격).
    public interface IRollTicker : IDisposable
    {
        void Tick(float gameDeltaTime, float realDeltaTime);
    }
}
