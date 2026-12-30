using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public sealed class ServerAuthRepository : IAuthRepository
    {
        private readonly IApiClient _apiClient;

        public ServerAuthRepository(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<ApiResult<AuthSession>> LoginAsync(Account account, CancellationToken cancellationToken)
        {
            return _apiClient.LoginAsync(account.Email, account.Password, cancellationToken);
        }

        public Task<ApiResult<AuthSession>> RegisterAsync(Account account, CancellationToken cancellationToken)
        {
            return _apiClient.RegisterAsync(account.Email, account.Password, cancellationToken);
        }

        public Task<ApiResult<AuthSession>> LoginAsGuestAsync(string guestId, CancellationToken cancellationToken)
        {
            return _apiClient.LoginAsGuestAsync(guestId, cancellationToken);
        }
    }
}
