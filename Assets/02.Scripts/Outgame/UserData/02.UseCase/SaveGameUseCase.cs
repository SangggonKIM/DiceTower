using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.UserData
{
    // 저장 시점 3가지(outgame.md 3절): 변경이 있을 때 약 20초 주기, 구매·업그레이드 직후, 포커스를 잃거나 일시정지할 때.
    public sealed class SaveGameUseCase
    {
        private const float AutoSaveIntervalSeconds = 20f;

        private readonly UserDataManager _userDataManager;
        private float _secondsSinceAutoSave;

        public SaveGameUseCase(UserDataManager userDataManager)
        {
            _userDataManager = userDataManager;
        }

        public bool AdvanceAutoSaveTimer(float realtimeDeltaSeconds)
        {
            _secondsSinceAutoSave += realtimeDeltaSeconds;
            if (_secondsSinceAutoSave < AutoSaveIntervalSeconds)
            {
                return false;
            }

            _secondsSinceAutoSave = 0f;
            return true;
        }

        public Task<ApiResult> SaveIfDirtyAsync(CancellationToken cancellationToken)
        {
            if (!_userDataManager.IsDirty)
            {
                return Task.FromResult(ApiResult.Ok());
            }

            return _userDataManager.SaveAsync(cancellationToken);
        }

        public Task<ApiResult> MarkDirtyAndSaveAsync(CancellationToken cancellationToken)
        {
            _userDataManager.MarkDirty();
            return _userDataManager.SaveAsync(cancellationToken);
        }
    }
}
