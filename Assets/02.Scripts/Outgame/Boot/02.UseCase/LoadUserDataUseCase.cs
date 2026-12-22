using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.Tables;
using Game.Outgame.UserData;

namespace Game.Outgame.Boot
{
    public sealed class LoadUserDataUseCase : IBootStep
    {
        private readonly TableManager _tableManager;
        private readonly UserDataManager _userDataManager;

        public LoadUserDataUseCase(TableManager tableManager, UserDataManager userDataManager)
        {
            _tableManager = tableManager;
            _userDataManager = userDataManager;
        }

        public BootStep Step
        {
            get { return BootStep.LoadUserData; }
        }

        public Task<ApiResult> RunAsync(CancellationToken cancellationToken)
        {
            if (!_tableManager.HasTables)
            {
                return Task.FromResult(ApiResult.Fail(ApiErrorCode.DataNotFound, "테이블을 먼저 불러와야 신규 유저 시작값을 만들 수 있다."));
            }

            return _userDataManager.LoadGameStateAsync(_tableManager.Tables.Balance, cancellationToken);
        }
    }
}
