using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Game.Data;
using Game.Network;

namespace Game.Outgame.Tables
{
    public sealed class ServerTableRepository : ITableRepository
    {
        private readonly IApiClient _apiClient;

        public ServerTableRepository(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<ApiResult<GameTables>> LoadTablesAsync(CancellationToken cancellationToken)
        {
            ApiResult<IReadOnlyDictionary<string, string>> response = await _apiClient.GetTablesAsync(TableKeys.All, cancellationToken);
            if (!response.IsSuccess)
            {
                return response.ToFailureOf<GameTables>();
            }

            if (!GameTables.TryCreate(response.Value, out GameTables tables, out IReadOnlyList<string> errors))
            {
                return ApiResult<GameTables>.Fail(ApiErrorCode.InvalidData, string.Join("\n", errors));
            }

            return ApiResult<GameTables>.Ok(tables);
        }
    }
}
