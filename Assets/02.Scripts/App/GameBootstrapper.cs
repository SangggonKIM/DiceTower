using Game.Common;
using Game.Data;
using Game.Effects;
using Game.Network;
using Game.Outgame.Auth;
using Game.Outgame.Boot;
using Game.Outgame.Settings;
using Game.Outgame.Tables;
using Game.Outgame.UserData;
using Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.App
{
    // 조립 지점. 객체 생성과 주입은 여기서만 하고, 씬이 바뀌어도 부팅 결과(테이블, 유저 데이터)를 들고 간다.
    public sealed class GameBootstrapper : SingletonBehaviour<GameBootstrapper>
    {
        private const string MainSceneName = "GameScene";

        [SerializeField] private BootScreenView _bootScreenView;
        [SerializeField] private LoginView _loginView;
        [SerializeField] private ErrorPopupView _errorPopupView;
        [SerializeField] private LoadingPopupView _loadingPopupView;
        [SerializeField] private AutoSaveDriver _autoSaveDriver;
        [SerializeField] private AudioManager _audioManager;

        private BootFlowManager _bootFlow;
        private RunBootUseCase _runBootUseCase;
        private SaveGameUseCase _saveGameUseCase;
        private SettingsManager _settingsManager;
        private ChangeVolumeUseCase _changeVolumeUseCase;

        public TableManager TableManager { get; private set; }

        public UserDataManager UserDataManager { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this)
            {
                return;
            }

            DontDestroyOnLoad(gameObject);
            ComposeBoot();
            SceneManager.sceneLoaded += ComposeLoadedMainScene;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_bootFlow != null)
            {
                _bootFlow.OnStepEntered -= LoadMainSceneWhenBooted;
                SceneManager.sceneLoaded -= ComposeLoadedMainScene;
            }
        }

        private void Start()
        {
            if (Instance != this)
            {
                return;
            }

            _runBootUseCase.RunAsync(destroyCancellationToken).Forget();
        }

        private void ComposeBoot()
        {
            IApiClient apiClient = ApiClientFactory.Create();
            var authManager = new AuthManager(new ServerAuthRepository(apiClient));
            TableManager = new TableManager(new ServerTableRepository(apiClient));
            UserDataManager = new UserDataManager(new ServerUserDataRepository(apiClient, new SaveMigrator(new ISaveMigrationStep[] { new SaveMigrationV1ToV2() })));

            _saveGameUseCase = new SaveGameUseCase(UserDataManager);
            _settingsManager = new SettingsManager(new PlayerPrefsSettingsRepository(), _audioManager);
            _changeVolumeUseCase = new ChangeVolumeUseCase(_settingsManager);

            _bootFlow = new BootFlowManager();
            _runBootUseCase = new RunBootUseCase(_bootFlow, new IBootStep[]
            {
                new WaitForLoginUseCase(authManager),
                new LoadTablesUseCase(TableManager),
                new LoadUserDataUseCase(TableManager, UserDataManager),
            });

            _bootFlow.OnStepEntered += LoadMainSceneWhenBooted;
            var accountRules = new AccountRules(new EmailSpecification(), new PasswordSpecification());
            _loginView.Construct(new LoginOrRegisterUseCase(authManager, accountRules));
            _bootScreenView.Construct(_bootFlow, _runBootUseCase, _errorPopupView, _loadingPopupView);
        }

        private void LoadMainSceneWhenBooted(BootStep step)
        {
            if (step == BootStep.Main)
            {
                _autoSaveDriver.Construct(_saveGameUseCase);
                SceneManager.LoadScene(MainSceneName);
            }
        }

        // sceneLoaded는 새 씬 오브젝트의 Awake 뒤, Start 전에 오므로 화면들이 첫 프레임 전에 주입을 받는다.
        private void ComposeLoadedMainScene(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != MainSceneName)
            {
                return;
            }

            if (!TryFindSceneComposer(scene, out GameSceneComposer composer))
            {
                Debug.LogError($"{MainSceneName} 루트에 {nameof(GameSceneComposer)}가 없어 게임 화면을 조립하지 못했습니다.");
                return;
            }

            composer.Compose(new GameSession(
                TableManager.Tables,
                UserDataManager.State,
                _saveGameUseCase,
                _settingsManager,
                _changeVolumeUseCase,
                _audioManager));
        }

        private static bool TryFindSceneComposer(Scene scene, out GameSceneComposer composer)
        {
            foreach (GameObject rootObject in scene.GetRootGameObjects())
            {
                if (rootObject.TryGetComponent(out composer))
                {
                    return true;
                }
            }

            composer = null;
            return false;
        }
    }
}
