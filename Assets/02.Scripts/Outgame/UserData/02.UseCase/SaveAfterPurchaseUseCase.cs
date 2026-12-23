using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.UserData
{
    // 구매(주사위, 강화) 직후 바로 저장한다(outgame.md 3절 b). 저장하는 동안에는 모든 구매 버튼을 막도록 상태를 알린다.
    // 저장이 실패해도 구매는 유지되고 dirty로 남아 다음 주기에 다시 저장된다.
    public sealed class SaveAfterPurchaseUseCase
    {
        private readonly SaveGameUseCase _saveGameUseCase;

        public SaveAfterPurchaseUseCase(SaveGameUseCase saveGameUseCase)
        {
            _saveGameUseCase = saveGameUseCase;
        }

        public event Action<bool> OnSavingChanged;

        public bool IsSaving { get; private set; }

        public async Task<ApiResult> SaveAfterPurchaseAsync(CancellationToken cancellationToken)
        {
            SetSaving(true);
            try
            {
                return await _saveGameUseCase.MarkDirtyAndSaveAsync(cancellationToken);
            }
            finally
            {
                SetSaving(false);
            }
        }

        private void SetSaving(bool isSaving)
        {
            IsSaving = isSaving;
            OnSavingChanged?.Invoke(isSaving);
        }
    }
}
