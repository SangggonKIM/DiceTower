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

        public async Task<ApiResult> RunAsync(CancellationToken cancellationToken)
        {
            if (!_tableManager.HasTables)
            {
                return ApiResult.Fail(ApiErrorCode.DataNotFound, "테이블을 먼저 불러와야 신규 유저 시작값을 만들 수 있다.");
            }

            ApiResult loadResult = await _userDataManager.LoadGameStateAsync(_tableManager.Tables.Balance, cancellationToken);
            if (!loadResult.IsSuccess || !_userDataManager.IsNewPlayer)
            {
                return loadResult;
            }

            // 가입 직후 바로 나가도 저장 기록이 남도록 시작 상태를 한 번 저장한다. 실패하면 이 단계에서 멈춰 재시도한다.
            _userDataManager.MarkDirty();
            return await _userDataManager.SaveAsync(cancellationToken);
        }
    }
}
