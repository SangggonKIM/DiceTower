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
            ISfxPlayer sfxPlayer,
            ISfxLoopPlayer sfxLoopPlayer,
            IBgmPlayer bgmPlayer,
            IBgmMuffler bgmMuffler,
            IBgmDucker bgmDucker)
        {
            SettingsManager = settingsManager;
            ChangeVolumeUseCase = changeVolumeUseCase;
            SfxPlayer = sfxPlayer;
            SfxLoopPlayer = sfxLoopPlayer;
            BgmPlayer = bgmPlayer;
            BgmMuffler = bgmMuffler;
            BgmDucker = bgmDucker;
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

        public ISfxLoopPlayer SfxLoopPlayer { get; }

        public IBgmPlayer BgmPlayer { get; }

        public IBgmMuffler BgmMuffler { get; }

        public IBgmDucker BgmDucker { get; }
    }
}
