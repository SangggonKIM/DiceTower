using System.Threading.Tasks;
using Game.Common;
using Game.Network;
using Game.Outgame.UserData;
using UnityEngine;

namespace Game.App
{
    // Unity 생명주기를 저장 UseCase에 넘기기만 한다. WebGL은 OnApplicationQuit이 불안정해서 포커스 이탈·일시정지와 주기 저장에 의존한다.
    public sealed class AutoSaveDriver : MonoBehaviour
    {
        private SaveGameUseCase _saveGameUseCase;

        private bool IsReady
        {
            get { return _saveGameUseCase != null; }
        }

        public void Construct(SaveGameUseCase saveGameUseCase)
        {
            _saveGameUseCase = saveGameUseCase;
        }

        private void Update()
        {
            if (IsReady && _saveGameUseCase.AdvanceAutoSaveTimer(Time.unscaledDeltaTime))
            {
                SaveIfDirtyAsync().Forget();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (IsReady && !hasFocus)
            {
                SaveIfDirtyAsync().Forget();
            }
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (IsReady && isPaused)
            {
                SaveIfDirtyAsync().Forget();
            }
        }

        private async Task SaveIfDirtyAsync()
        {
            ApiResult result = await _saveGameUseCase.SaveIfDirtyAsync(destroyCancellationToken);
            if (!result.IsSuccess)
            {
                Debug.LogWarning($"자동 저장 실패, 다음 주기에 다시 시도합니다. ({result.ErrorCode}) {result.Message}");
            }
        }
    }
}
