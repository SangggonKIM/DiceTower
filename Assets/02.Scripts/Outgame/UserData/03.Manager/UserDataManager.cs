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

        public async Task<ApiResult> LoadGameStateAsync(BalanceTable balance, CancellationToken cancellationToken)
        {
            ApiResult<SaveData> result = await _userDataRepository.LoadSaveDataAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                return result.WithoutValue();
            }

            IsNewPlayer = result.Value == null;
            State = IsNewPlayer ? GameState.CreateNew(balance) : GameState.FromSaveData(result.Value);
            return ApiResult.Ok();
        }
    }
}
