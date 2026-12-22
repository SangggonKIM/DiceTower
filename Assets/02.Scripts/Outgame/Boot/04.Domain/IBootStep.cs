using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Boot
{
    public interface IBootStep
    {
        BootStep Step { get; }

        Task<ApiResult> RunAsync(CancellationToken cancellationToken);
    }
}
