using Game.Core;
using Game.Data;

namespace Game.App
{
    public sealed class GameSession
    {
        public GameSession(GameTables tables, GameState state)
        {
            Tables = tables;
            State = state;
        }

        public GameTables Tables { get; }

        public GameState State { get; }
    }
}
