using System;
using Game.Core;
using Game.Data;

namespace Game.App
{
    // 게임에 이미 있는 지급 기능만 써서 화면을 다시 열지 않고 바로 반영한다.
    public sealed class LiveStateCheat : ITestCheat
    {
        private readonly Action<GameState, GameTables> _changeState;

        public LiveStateCheat(string label, Action<GameState, GameTables> changeState)
        {
            Label = label;
            _changeState = changeState;
        }

        public string Label { get; }

        public void Apply(ITestGameSession session)
        {
            _changeState(session.State, session.Tables);
        }
    }
}
