using Game.Common;
using Game.Data;
using Game.Network;
using Game.Outgame.Auth;
using Game.Outgame.Boot;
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

        private BootFlowManager _bootFlow;
        private RunBootUseCase _runBootUseCase;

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
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_bootFlow != null)
            {
                _bootFlow.OnStepEntered -= LoadMainSceneWhenBooted;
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
            UserDataManager = new UserDataManager(new ServerUserDataRepository(apiClient, new SaveMigrator(new ISaveMigrationStep[0])));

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
                SceneManager.LoadScene(MainSceneName);
            }
        }
    }
}
