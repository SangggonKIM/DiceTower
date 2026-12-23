using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Shop
{
    // 확인(골드·살 수 있는 수량) → 상점에 지급 요청 → 바로 저장. 주사위 구매와 승급 상점이 같이 쓴다.
    public sealed class PurchaseFromShopUseCase
    {
        private readonly IQuantityShop _shop;
        private readonly SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public PurchaseFromShopUseCase(IQuantityShop shop, SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _shop = shop;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
        }

        public async Task<ShopPurchaseResult> PurchaseSelectedQuantityAsync(CancellationToken cancellationToken)
        {
            if (_saveAfterPurchaseUseCase.IsSaving)
            {
                return new ShopPurchaseResult(ShopPurchaseStatus.AlreadyPurchasing);
            }

            ShopQuote quote = _shop.CreateQuote();
            if (quote.Quantity <= 0 || !quote.CanAfford)
            {
                return new ShopPurchaseResult(ShopPurchaseStatus.NotAffordable);
            }

            _shop.Purchase(quote);

            ApiResult saveResult = await _saveAfterPurchaseUseCase.SaveAfterPurchaseAsync(cancellationToken);
            return saveResult.IsSuccess
                ? new ShopPurchaseResult(ShopPurchaseStatus.Purchased)
                : new ShopPurchaseResult(ShopPurchaseStatus.PurchasedButSaveFailed, saveResult.ErrorCode);
        }
    }
}
