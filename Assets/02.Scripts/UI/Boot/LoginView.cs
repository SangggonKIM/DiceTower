using System.Threading.Tasks;
using Game.Common;
using Game.Network;
using Game.Outgame.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class LoginView : ViewBase
    {
        private const string RequestingMessage = "로그인 중...";

        [SerializeField] private TMP_InputField _emailInput;
        [SerializeField] private TMP_InputField _passwordInput;
        [SerializeField] private InputFieldFrameView _emailFrame;
        [SerializeField] private InputFieldFrameView _passwordFrame;
        [SerializeField] private LoginFormMotionView _formMotion;
        [SerializeField] private Button _loginButton;
        [SerializeField] private TMP_Text _statusText;

        private LoginOrRegisterUseCase _loginOrRegisterUseCase;
        private ILoginCinematic _loginCinematic;
        private bool _isRequesting;

        public void Construct(LoginOrRegisterUseCase loginOrRegisterUseCase, ILoginCinematic loginCinematic)
        {
            _loginOrRegisterUseCase = loginOrRegisterUseCase;
            _loginCinematic = loginCinematic;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _emailInput.onValueChanged.AddListener(ValidateInput);
            _passwordInput.onValueChanged.AddListener(ValidateInput);
            _emailInput.onSubmit.AddListener(PressLoginButton);
            _passwordInput.onSubmit.AddListener(PressLoginButton);
            _loginButton.onClick.AddListener(RequestLogin);
            _statusText.text = string.Empty;
            _loginButton.interactable = false;
        }

        protected override void Unsubscribe()
        {
            _emailInput.onValueChanged.RemoveListener(ValidateInput);
            _passwordInput.onValueChanged.RemoveListener(ValidateInput);
            _emailInput.onSubmit.RemoveListener(PressLoginButton);
            _passwordInput.onSubmit.RemoveListener(PressLoginButton);
            _loginButton.onClick.RemoveListener(RequestLogin);
        }

        private void ValidateInput(string changedText)
        {
            if (_isRequesting)
            {
                return;
            }

            _emailFrame.ShowNormal();
            _passwordFrame.ShowNormal();
            string violation = _loginOrRegisterUseCase.FindInputViolation(_emailInput.text, _passwordInput.text);
            _statusText.text = violation;
            _loginButton.interactable = violation.Length == 0;
        }

        // Enter도 버튼을 누른 것과 같은 길로 보내야 비활성 검사, 눌리는 모습, 클릭음이 똑같이 적용된다.
        private void PressLoginButton(string submittedText)
        {
            ExecuteEvents.Execute(_loginButton.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
        }

        private void RequestLogin()
        {
            if (_isRequesting)
            {
                return;
            }

            LoginOrRegisterAsync().Forget();
        }

        private async Task LoginOrRegisterAsync()
        {
            SetRequesting(true);
            _statusText.text = RequestingMessage;
            _formMotion.PlaySubmitWave();

            ApiResult result = await _loginOrRegisterUseCase.LoginOrRegisterAsync(_emailInput.text, _passwordInput.text, destroyCancellationToken);
            if (result.IsSuccess)
            {
                _statusText.text = string.Empty;
                return;
            }

            Debug.LogWarning($"로그인 실패 {result.ErrorCode}: {result.Message}");
            _loginCinematic.BeginShaking();
            _loginCinematic.RevealFailure(result.ErrorCode, () => ReturnToForm(result.ErrorCode));
        }

        private void ReturnToForm(ApiErrorCode errorCode)
        {
            _emailFrame.ShowError();
            _passwordFrame.ShowError();
            _loginCinematic.ReturnToForm(() => ShowFailure(errorCode));
        }

        private void ShowFailure(ApiErrorCode errorCode)
        {
            _statusText.text = ApiErrorMessages.ToNumberedPlayerMessage(errorCode);
            SetRequesting(false);
            _formMotion.PlayFailureShake();
        }

        private void SetRequesting(bool isRequesting)
        {
            _isRequesting = isRequesting;
            _emailInput.interactable = !isRequesting;
            _passwordInput.interactable = !isRequesting;
            _loginButton.interactable = !isRequesting;
        }
    }
}
