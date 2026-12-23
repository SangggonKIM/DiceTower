using Game.Core;

namespace Game.Ingame
{
    // 클리어 화면의 플레이 시간. GameScene에 있는 동안 실제 시간으로 센다.
    public sealed class PlayTimeTracker : IRollTicker
    {
        private readonly GameState _state;

        public PlayTimeTracker(GameState state)
        {
            _state = state;
        }

        public void Tick(float gameDeltaTime, float realDeltaTime)
        {
            _state.AddPlayTime(realDeltaTime);
        }

        public void Dispose()
        {
        }
    }
}
