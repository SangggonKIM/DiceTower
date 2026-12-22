using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class AuthManager
    {
        private readonly IAuthRepository _authRepository;

        // RunContinuationsAsynchronously는 WebGL(스레드 없음)에서 이어지는 코드가 실행되지 않아 쓰지 않는다(PlayFabAsync 참고).
        private readonly TaskCompletionSource<AuthSession> _loginCompletion = new TaskCompletionSource<AuthSession>();

        public AuthManager(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public event Action<AuthSession> OnLoggedIn;

        public AuthSession Session { get; private set; }

        public bool IsLoggedIn
        {
            get { return Session != null; }
        }

        public async Task<ApiResult> LoginAsync(Account account, CancellationToken cancellationToken)
        {
            ApiResult<AuthSession> result = await _authRepository.LoginAsync(account, cancellationToken);
            return AcceptSession(result);
        }

        public async Task<ApiResult> RegisterAsync(Account account, CancellationToken cancellationToken)
        {
            ApiResult<AuthSession> result = await _authRepository.RegisterAsync(account, cancellationToken);
            return AcceptSession(result);
        }

        public async Task WaitForLoginAsync(CancellationToken cancellationToken)
        {
            if (IsLoggedIn)
            {
                return;
            }

            var cancellation = new TaskCompletionSource<bool>();
            using (cancellationToken.Register(() => cancellation.TrySetCanceled()))
            {
                await Task.WhenAny(_loginCompletion.Task, cancellation.Task);
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        private ApiResult AcceptSession(ApiResult<AuthSession> result)
        {
            if (result.IsSuccess)
            {
                Session = result.Value;
                _loginCompletion.TrySetResult(Session);
                OnLoggedIn?.Invoke(Session);
            }

            return result.WithoutValue();
        }
    }
}
