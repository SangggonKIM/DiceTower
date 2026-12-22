using System.Threading;
using System.Threading.Tasks;
using Game.Core;
using Game.Data;
using Game.Network;

namespace Game.Outgame.UserData
{
    public sealed class UserDataManager
    {
        private readonly IUserDataRepository _userDataRepository;

        public UserDataManager(IUserDataRepository userDataRepository)
        {
            _userDataRepository = userDataRepository;
        }

        public GameState State { get; private set; }

        public bool IsNewPlayer { get; private set; }

        public bool IsDirty { get; private set; }

        public bool IsSaving { get; private set; }

        public void MarkDirty()
        {
            IsDirty = true;
        }

        // 동시 저장 금지: 저장 중에 들어온 변경은 IsDirty로만 남고, 진행 중인 저장이 끝나면 최신 상태로 한 번 더 저장한다.
        public async Task<ApiResult> SaveAsync(CancellationToken cancellationToken)
        {
            if (State == null)
            {
                return ApiResult.Fail(ApiErrorCode.DataNotFound, "불러온 게임 상태가 없어 저장할 수 없다.");
            }

            if (IsSaving)
            {
                return ApiResult.Ok();
            }

            IsSaving = true;
            try
            {
                ApiResult result = ApiResult.Ok();
                while (IsDirty && result.IsSuccess)
                {
                    result = await SaveLatestStateAsync(cancellationToken);
                }

                return result;
            }
            finally
            {
                IsSaving = false;
            }
        }

        public async Task<ApiResult> LoadGameStateAsync(BalanceTable balance, CancellationToken cancellationToken)
        {
            ApiResult<SaveData> result = await _userDataRepository.LoadSaveDataAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                return result.WithoutValue();
            }

            IsNewPlayer = result.Value == null;
            State = IsNewPlayer ? GameState.CreateNew(balance) : GameState.FromSaveData(result.Value);
            State.OnStateChanged += MarkDirty;
            return ApiResult.Ok();
        }

        // 실패하거나 취소되면 IsDirty를 되살려 다음 저장 주기에 다시 시도한다.
        private async Task<ApiResult> SaveLatestStateAsync(CancellationToken cancellationToken)
        {
            IsDirty = false;
            ApiResult result;
            try
            {
                result = await _userDataRepository.SaveSaveDataAsync(State.ToSaveData(), cancellationToken);
            }
            catch
            {
                IsDirty = true;
                throw;
            }

            if (!result.IsSuccess)
            {
                IsDirty = true;
            }

            return result;
        }
    }
}
