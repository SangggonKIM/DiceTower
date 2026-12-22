using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class RegisterUseCase
    {
        private readonly AuthManager _authManager;

        public RegisterUseCase(AuthManager authManager)
        {
            _authManager = authManager;
        }

        public Task<ApiResult> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken)
        {
            return _authManager.RegisterAsync(username, email, password, cancellationToken);
        }
    }
}
