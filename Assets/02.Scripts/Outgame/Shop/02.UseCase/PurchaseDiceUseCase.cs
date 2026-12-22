using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Shop
{
    // 확인(골드·빈자리) → 종류 뽑기와 지급 → 바로 저장(outgame.md 3절 b). 저장이 실패해도 구매는 유지되고 dirty로 남아 다음 주기에 다시 저장한다.
    public sealed class PurchaseDiceUseCase
    {
        private readonly DiceShopManager _shopManager;
        private readonly SaveGameUseCase _saveGameUseCase;

        public PurchaseDiceUseCase(DiceShopManager shopManager, SaveGameUseCase saveGameUseCase)
        {
            _shopManager = shopManager;
            _saveGameUseCase = saveGameUseCase;
        }

        public event Action<bool> OnPurchasingChanged;

        public bool IsPurchasing { get; private set; }

        public async Task<DicePurchaseResult> PurchaseSelectedDiceAsync(CancellationToken cancellationToken)
        {
            if (IsPurchasing)
            {
                return new DicePurchaseResult(DicePurchaseStatus.AlreadyPurchasing);
            }

            DicePurchaseQuote quote = _shopManager.CreateQuote();
            if (quote.Quantity <= 0 || !quote.CanAfford)
            {
                return new DicePurchaseResult(DicePurchaseStatus.NotAffordable);
            }

            _shopManager.PurchaseDice(quote);

            SetPurchasing(true);
            try
            {
                ApiResult saveResult = await _saveGameUseCase.MarkDirtyAndSaveAsync(cancellationToken);
                return saveResult.IsSuccess
                    ? new DicePurchaseResult(DicePurchaseStatus.Purchased)
                    : new DicePurchaseResult(DicePurchaseStatus.PurchasedButSaveFailed, saveResult.ErrorCode);
            }
            finally
            {
                SetPurchasing(false);
            }
        }

        private void SetPurchasing(bool isPurchasing)
        {
            IsPurchasing = isPurchasing;
            OnPurchasingChanged?.Invoke(isPurchasing);
        }
    }
}
