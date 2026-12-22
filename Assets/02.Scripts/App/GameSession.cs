using Game.Core;
using Game.Data;
using Game.Outgame.UserData;

namespace Game.App
{
    public sealed class GameSession
    {
        public GameSession(GameTables tables, GameState state, SaveGameUseCase saveGameUseCase)
        {
            Tables = tables;
            State = state;
            SaveGameUseCase = saveGameUseCase;
        }

        public GameTables Tables { get; }

        public GameState State { get; }

        public SaveGameUseCase SaveGameUseCase { get; }
    }
}
