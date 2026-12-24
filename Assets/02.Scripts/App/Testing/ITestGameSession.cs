using Game.Core;
using Game.Data;

namespace Game.App
{
    public interface ITestGameSession
    {
        GameTables Tables { get; }

        GameState State { get; }

        void RestartWith(SaveData saveData);

        void StartNewGame();
    }
}
