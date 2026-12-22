using System.Threading;
using System.Threading.Tasks;
using Game.Data;
using Game.Network;

namespace Game.Outgame.UserData
{
    public interface IUserDataRepository
    {
        // 저장 기록이 없는 신규 유저는 성공 + null.
        Task<ApiResult<SaveData>> LoadSaveDataAsync(CancellationToken cancellationToken);

        Task<ApiResult> SaveSaveDataAsync(SaveData saveData, CancellationToken cancellationToken);
    }
}
