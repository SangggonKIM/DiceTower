using System.Threading;
using System.Threading.Tasks;
using Game.Data;
using Game.Network;

namespace Game.Outgame.Tables
{
    public interface ITableRepository
    {
        Task<ApiResult<GameTables>> LoadTablesAsync(CancellationToken cancellationToken);
    }
}
