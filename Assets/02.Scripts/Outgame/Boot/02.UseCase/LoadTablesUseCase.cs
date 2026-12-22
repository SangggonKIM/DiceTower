using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.Tables;

namespace Game.Outgame.Boot
{
    public sealed class LoadTablesUseCase : IBootStep
    {
        private readonly TableManager _tableManager;

        public LoadTablesUseCase(TableManager tableManager)
        {
            _tableManager = tableManager;
        }

        public BootStep Step
        {
            get { return BootStep.LoadTables; }
        }

        public Task<ApiResult> RunAsync(CancellationToken cancellationToken)
        {
            return _tableManager.LoadTablesAsync(cancellationToken);
        }
    }
}
