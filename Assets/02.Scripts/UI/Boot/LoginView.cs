using System;
using System.Threading.Tasks;
using Game.Common;
using Game.Network;
using Game.Outgame.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class LoginView : ViewBase
    {
        private const string RequestingMessage = "서버에 연결하는 중...";

        [SerializeField] private TMP_InputField _usernameInput;
        [SerializeField] private TMP_InputField _emailInput;
        [SerializeField] private TMP_InputField _passwordInput;
        [SerializeField] private Button _loginButton;
        [SerializeField] private Button _registerButton;
        [SerializeField] private TMP_Text _statusText;

        private LoginUseCase _loginUseCase;
        private RegisterUseCase _registerUseCase;

        public void Construct(LoginUseCase loginUseCase, RegisterUseCase registerUseCase)
        {
            _loginUseCase = loginUseCase;
            _registerUseCase = registerUseCase;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _loginButton.onClick.AddListener(RequestLogin);
            _registerButton.onClick.AddListener(RequestRegister);
        }

        protected override void Unsubscribe()
        {
            _loginButton.onClick.RemoveListener(RequestLogin);
            _registerButton.onClick.RemoveListener(RequestRegister);
        }

        private void RequestLogin()
        {
            SubmitAsync(() => _loginUseCase.LoginAsync(_usernameInput.text, _passwordInput.text, destroyCancellationToken)).Forget();
        }

        private void RequestRegister()
        {
            SubmitAsync(() => _registerUseCase.RegisterAsync(_usernameInput.text, _emailInput.text, _passwordInput.text, destroyCancellationToken)).Forget();
        }

        private async Task SubmitAsync(Func<Task<ApiResult>> sendRequestAsync)
        {
            SetButtonsInteractable(false);
            _statusText.text = RequestingMessage;

            ApiResult result = await sendRequestAsync();
            if (result.IsSuccess)
            {
                _statusText.text = string.Empty;
                return;
            }

            Debug.LogWarning($"로그인/가입 실패 {result.ErrorCode}: {result.Message}");
            _statusText.text = ApiErrorMessages.ToPlayerMessage(result.ErrorCode);
            SetButtonsInteractable(true);
        }

        private void SetButtonsInteractable(bool isInteractable)
        {
            _loginButton.interactable = isInteractable;
            _registerButton.interactable = isInteractable;
        }
    }
}
