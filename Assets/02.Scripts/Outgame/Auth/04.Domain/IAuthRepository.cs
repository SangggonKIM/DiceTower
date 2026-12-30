using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Auth
{
    public interface IAuthRepository
    {
        Task<ApiResult<AuthSession>> LoginAsync(Account account, CancellationToken cancellationToken);

        Task<ApiResult<AuthSession>> RegisterAsync(Account account, CancellationToken cancellationToken);

        Task<ApiResult<AuthSession>> LoginAsGuestAsync(string guestId, CancellationToken cancellationToken);
    }
}
