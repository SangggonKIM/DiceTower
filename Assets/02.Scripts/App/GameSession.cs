using Game.Common;
using Game.Core;
using Game.Data;
using Game.Outgame.Settings;
using Game.Outgame.UserData;

namespace Game.App
{
    public sealed class GameSession
    {
        public GameSession(
            GameTables tables,
            GameState state,
            SaveGameUseCase saveGameUseCase,
            SettingsManager settingsManager,
            ChangeVolumeUseCase changeVolumeUseCase,
            ISfxPlayer sfxPlayer)
        {
            SettingsManager = settingsManager;
            ChangeVolumeUseCase = changeVolumeUseCase;
            SfxPlayer = sfxPlayer;
            Tables = tables;
            State = state;
            SaveGameUseCase = saveGameUseCase;
        }

        public GameTables Tables { get; }

        public GameState State { get; }

        public SaveGameUseCase SaveGameUseCase { get; }

        public SettingsManager SettingsManager { get; }

        public ChangeVolumeUseCase ChangeVolumeUseCase { get; }

        public ISfxPlayer SfxPlayer { get; }
    }
}
