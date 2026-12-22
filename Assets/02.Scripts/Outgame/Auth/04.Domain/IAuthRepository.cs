using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public interface IAuthRepository
    {
        Task<ApiResult<AuthSession>> LoginAsync(string username, string password, CancellationToken cancellationToken);

        Task<ApiResult<AuthSession>> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken);
    }
}
