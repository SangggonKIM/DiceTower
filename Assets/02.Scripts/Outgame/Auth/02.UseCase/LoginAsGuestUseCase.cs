using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class LoginAsGuestUseCase
    {
        private readonly AuthManager _authManager;

        public LoginAsGuestUseCase(AuthManager authManager)
        {
            _authManager = authManager;
        }

        public Task<ApiResult> LoginAsGuestAsync(CancellationToken cancellationToken)
        {
            return _authManager.LoginAsGuestAsync(cancellationToken);
        }
    }
}
