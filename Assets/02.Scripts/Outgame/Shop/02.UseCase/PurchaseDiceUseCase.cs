using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Shop
{
    // 확인(골드·빈자리) → 종류 뽑기와 지급 → 바로 저장.
    public sealed class PurchaseDiceUseCase
    {
        private readonly DiceShopManager _shopManager;
        private readonly SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public PurchaseDiceUseCase(DiceShopManager shopManager, SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _shopManager = shopManager;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
        }

        public async Task<DicePurchaseResult> PurchaseSelectedDiceAsync(CancellationToken cancellationToken)
        {
            if (_saveAfterPurchaseUseCase.IsSaving)
            {
                return new DicePurchaseResult(DicePurchaseStatus.AlreadyPurchasing);
            }

            DicePurchaseQuote quote = _shopManager.CreateQuote();
            if (quote.Quantity <= 0 || !quote.CanAfford)
            {
                return new DicePurchaseResult(DicePurchaseStatus.NotAffordable);
            }

            _shopManager.PurchaseDice(quote);

            ApiResult saveResult = await _saveAfterPurchaseUseCase.SaveAfterPurchaseAsync(cancellationToken);
            return saveResult.IsSuccess
                ? new DicePurchaseResult(DicePurchaseStatus.Purchased)
                : new DicePurchaseResult(DicePurchaseStatus.PurchasedButSaveFailed, saveResult.ErrorCode);
        }
    }
}
