using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class AuthManager
    {
        private readonly IAuthRepository _authRepository;
        private readonly TaskCompletionSource<AuthSession> _loginCompletion =
            new TaskCompletionSource<AuthSession>(TaskCreationOptions.RunContinuationsAsynchronously);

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

        public async Task<ApiResult> LoginAsync(string username, string password, CancellationToken cancellationToken)
        {
            ApiResult<AuthSession> result = await _authRepository.LoginAsync(username, password, cancellationToken);
            return AcceptSession(result);
        }

        public async Task<ApiResult> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken)
        {
            ApiResult<AuthSession> result = await _authRepository.RegisterAsync(username, email, password, cancellationToken);
            return AcceptSession(result);
        }

        public async Task WaitForLoginAsync(CancellationToken cancellationToken)
        {
            if (IsLoggedIn)
            {
                return;
            }

            var cancellation = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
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
