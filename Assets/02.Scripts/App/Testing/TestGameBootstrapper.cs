using System.Threading.Tasks;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Effects;
using Game.Network;
using Game.Outgame.Settings;
using Game.Outgame.Tables;
using Game.Outgame.UserData;
using Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.App
{
    // TestGameScene의 조립 지점. 로그인·서버 없이 진짜 GameScene을 열고 그 위에 테스트 패널을 띄운다.
    // USE_MOCK_API와 상관없이 테이블은 항상 MockTables에서 읽고, 저장은 메모리에만 한다.
    public sealed class TestGameBootstrapper : MonoBehaviour, ITestGameSession
    {
        [SerializeField] private AudioManager _audioManager;
        [SerializeField] private GameCursorView _gameCursorView;
        [SerializeField] private TestCheatPanel _cheatPanel;

        private TableManager _tableManager;
        private UserDataManager _userDataManager;
        private SaveGameUseCase _saveGameUseCase;
        private SettingsManager _settingsManager;
        private ChangeVolumeUseCase _changeVolumeUseCase;

        public GameTables Tables
        {
            get { return _tableManager.Tables; }
        }

        public GameState State
        {
            get { return _userDataManager.State; }
        }

        public void RestartWith(SaveData saveData)
        {
            OpenGameSceneAsync(saveData).Forget();
        }

        public void StartNewGame()
        {
            OpenGameSceneAsync(null).Forget();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += ComposeGameScene;
        }

        private void Start()
        {
            StartTestAsync().Forget();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= ComposeGameScene;
            _cheatPanel.OnGoldRequested -= GrantRequestedGold;
        }

        private async Task StartTestAsync()
        {
            _settingsManager = new SettingsManager(new PlayerPrefsSettingsRepository(), _audioManager);
            _changeVolumeUseCase = new ChangeVolumeUseCase(_settingsManager);
            _tableManager = new TableManager(new ServerTableRepository(new MockApiClient()));
            ApiResult tableResult = await _tableManager.LoadTablesAsync(destroyCancellationToken);
            if (!tableResult.IsSuccess)
            {
                Debug.LogError($"테스트 테이블을 읽지 못했습니다. ({tableResult.ErrorCode}) {tableResult.Message}");
                return;
            }

            await OpenGameSceneAsync(null);
            _cheatPanel.Construct(this, TestCheatCatalog.CreateGroups());
            _cheatPanel.OnGoldRequested += GrantRequestedGold;
        }

        private async Task OpenGameSceneAsync(SaveData saveData)
        {
            _userDataManager = new UserDataManager(new InMemoryUserDataRepository(saveData));
            _saveGameUseCase = new SaveGameUseCase(_userDataManager);
            await _userDataManager.LoadGameStateAsync(Tables.Balance, destroyCancellationToken);

            // 진짜 게임은 GameScene을 다시 열지 않아서, 씬과 함께 사라질 대상을 잡은 연출과 소리를 여기서 끊는다.
            _audioManager.StopSfxLoop();
            DOTween.KillAll();
            SceneManager.LoadScene(GameSceneComposer.SceneName);
        }

        private void ComposeGameScene(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != GameSceneComposer.SceneName)
            {
                return;
            }

            GameSceneComposer.ComposeScene(scene, new GameSession(
                Tables,
                State,
                _saveGameUseCase,
                _settingsManager,
                _changeVolumeUseCase,
                _audioManager,
                _audioManager,
                _audioManager,
                _audioManager,
                _audioManager,
                _gameCursorView));
        }

        private void GrantRequestedGold(double gold)
        {
            State.GrantGold(gold);
        }
    }
}
