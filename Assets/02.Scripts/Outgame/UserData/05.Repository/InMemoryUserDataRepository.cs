using System.Threading;
using System.Threading.Tasks;
using Game.Data;
using Game.Network;

namespace Game.Outgame.UserData
{
    // 테스트 씬용. 서버에도 PlayerPrefs에도 남기지 않아서 진짜 계정 기록을 건드리지 않는다.
    public sealed class InMemoryUserDataRepository : IUserDataRepository
    {
        private SaveData _saveData;

        public InMemoryUserDataRepository(SaveData initialSaveData)
        {
            _saveData = initialSaveData;
        }

        public Task<ApiResult<SaveData>> LoadSaveDataAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(ApiResult<SaveData>.Ok(_saveData));
        }

        public Task<ApiResult> SaveSaveDataAsync(SaveData saveData, CancellationToken cancellationToken)
        {
            _saveData = saveData;
            return Task.FromResult(ApiResult.Ok());
        }
    }
}
