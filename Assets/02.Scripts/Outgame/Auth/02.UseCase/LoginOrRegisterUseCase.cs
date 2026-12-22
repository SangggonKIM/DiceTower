using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class LoginOrRegisterUseCase
    {
        private readonly AuthManager _authManager;
        private readonly AccountRules _accountRules;

        public LoginOrRegisterUseCase(AuthManager authManager, AccountRules accountRules)
        {
            _authManager = authManager;
            _accountRules = accountRules;
        }

        public string FindInputViolation(string email, string password)
        {
            return _accountRules.FindViolation(email, password);
        }

        public async Task<ApiResult> LoginOrRegisterAsync(string email, string password, CancellationToken cancellationToken)
        {
            if (!_accountRules.TryCreateAccount(email, password, out Account account, out string violation))
            {
                return ApiResult.Fail(ApiErrorCode.InvalidInput, violation);
            }

            ApiResult loginResult = await _authManager.LoginAsync(account, cancellationToken);
            if (!IsUnregisteredOrWrongPassword(loginResult))
            {
                return loginResult;
            }

            ApiResult registerResult = await _authManager.RegisterAsync(account, cancellationToken);
            bool isExistingAccount = registerResult.ErrorCode == ApiErrorCode.EmailTaken;
            return isExistingAccount ? ApiResult.Fail(ApiErrorCode.InvalidCredentials, registerResult.Message) : registerResult;
        }

        // 서버가 없는 이메일과 틀린 비밀번호를 같은 코드로 줄 수 있어서 둘 다 가입을 시도해 보고, 이미 있는 이메일이면 비밀번호 오류로 확정한다.
        private static bool IsUnregisteredOrWrongPassword(ApiResult loginResult)
        {
            return loginResult.ErrorCode == ApiErrorCode.AccountNotFound || loginResult.ErrorCode == ApiErrorCode.InvalidCredentials;
        }
    }
}
