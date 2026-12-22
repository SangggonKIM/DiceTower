using System.Threading;
using System.Threading.Tasks;
using Game.Data;
using Game.Network;

namespace Game.Outgame.Tables
{
    public sealed class TableManager
    {
        private readonly ITableRepository _tableRepository;

        public TableManager(ITableRepository tableRepository)
        {
            _tableRepository = tableRepository;
        }

        public GameTables Tables { get; private set; }

        public bool HasTables
        {
            get { return Tables != null; }
        }

        public async Task<ApiResult> LoadTablesAsync(CancellationToken cancellationToken)
        {
            ApiResult<GameTables> result = await _tableRepository.LoadTablesAsync(cancellationToken);
            if (result.IsSuccess)
            {
                Tables = result.Value;
            }

            return result.WithoutValue();
        }
    }
}
