using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class LoginUseCase
    {
        private readonly AuthManager _authManager;

        public LoginUseCase(AuthManager authManager)
        {
            _authManager = authManager;
        }

        public Task<ApiResult> LoginAsync(string username, string password, CancellationToken cancellationToken)
        {
            return _authManager.LoginAsync(username, password, cancellationToken);
        }
    }
}
