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

        public Task<ApiResult<AuthSession>> LoginAsync(string username, string password, CancellationToken cancellationToken)
        {
            return _apiClient.LoginAsync(username, password, cancellationToken);
        }

        public Task<ApiResult<AuthSession>> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken)
        {
            return _apiClient.RegisterAsync(username, email, password, cancellationToken);
        }
    }
}
