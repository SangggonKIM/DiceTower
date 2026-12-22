using Game.Common;
using Game.Network;
using Game.Outgame.Boot;
using UnityEngine;

namespace Game.UI
{
    public sealed class BootScreenView : ViewBase
    {
        private const string LoadingTablesMessage = "게임 데이터를 불러오는 중...";
        private const string LoadingUserDataMessage = "저장 데이터를 불러오는 중...";

        [SerializeField] private GameObject _loginPanel;

        private BootFlowManager _bootFlow;
        private RunBootUseCase _runBootUseCase;
        private IErrorPopup _errorPopup;
        private ILoadingPopup _loadingPopup;

        public void Construct(BootFlowManager bootFlow, RunBootUseCase runBootUseCase, IErrorPopup errorPopup, ILoadingPopup loadingPopup)
        {
            _bootFlow = bootFlow;
            _runBootUseCase = runBootUseCase;
            _errorPopup = errorPopup;
            _loadingPopup = loadingPopup;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _bootFlow.OnStepEntered += ShowStep;
            _bootFlow.OnStepFailed += ShowFailure;
            ShowStep(_bootFlow.CurrentStep);
        }

        protected override void Unsubscribe()
        {
            _bootFlow.OnStepEntered -= ShowStep;
            _bootFlow.OnStepFailed -= ShowFailure;
        }

        private void ShowStep(BootStep step)
        {
            _loginPanel.SetActive(step == BootStep.Login);
            _errorPopup.Hide();

            switch (step)
            {
                case BootStep.LoadTables:
                    _loadingPopup.Show(LoadingTablesMessage);
                    break;
                case BootStep.LoadUserData:
                    _loadingPopup.Show(LoadingUserDataMessage);
                    break;
                default:
                    _loadingPopup.Hide();
                    break;
            }
        }

        private void ShowFailure(BootStep step, ApiResult failure)
        {
            Debug.LogWarning($"부팅 실패 [{step}] {failure.ErrorCode}: {failure.Message}");
            _loadingPopup.Hide();
            _errorPopup.Show(ApiErrorMessages.ToPlayerMessage(failure.ErrorCode), RetryBoot, QuitGame);
        }

        private void RetryBoot()
        {
            _runBootUseCase.RunAsync(destroyCancellationToken).Forget();
        }

        private void QuitGame()
        {
            Application.Quit();
        }
    }
}
