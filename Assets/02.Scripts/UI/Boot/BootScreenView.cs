using Game.Common;
using Game.Network;
using Game.Outgame.Boot;
using UnityEngine;

namespace Game.UI
{
    public sealed class BootScreenView : ViewBase
    {
        private BootFlowManager _bootFlow;
        private RunBootUseCase _runBootUseCase;
        private IErrorPopup _errorPopup;
        private ILoginCinematic _loginCinematic;

        public void Construct(BootFlowManager bootFlow, RunBootUseCase runBootUseCase, IErrorPopup errorPopup, ILoginCinematic loginCinematic)
        {
            _bootFlow = bootFlow;
            _runBootUseCase = runBootUseCase;
            _errorPopup = errorPopup;
            _loginCinematic = loginCinematic;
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
            _errorPopup.Hide();

            switch (step)
            {
                case BootStep.LoadTables:
                case BootStep.LoadUserData:
                    _loginCinematic.BeginShaking();
                    break;
                case BootStep.Main:
                    _loginCinematic.RevealConnected();
                    break;
            }
        }

        private void ShowFailure(BootStep step, ApiResult failure)
        {
            Debug.LogWarning($"부팅 실패 [{step}] {failure.ErrorCode}: {failure.Message}");
            _loginCinematic.RevealFailure(failure.ErrorCode, () => ShowRetryPopup(failure.ErrorCode));
        }

        private void ShowRetryPopup(ApiErrorCode errorCode)
        {
            _errorPopup.Show(ApiErrorMessages.ToNumberedPlayerMessage(errorCode), RetryBoot, QuitGame);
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
