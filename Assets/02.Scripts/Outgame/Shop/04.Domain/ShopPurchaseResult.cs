using Game.Network;

namespace Game.Outgame.Shop
{
    public readonly struct ShopPurchaseResult
    {
        public ShopPurchaseResult(ShopPurchaseStatus status, ApiErrorCode saveErrorCode = ApiErrorCode.None)
        {
            Status = status;
            SaveErrorCode = saveErrorCode;
        }

        public ShopPurchaseStatus Status { get; }

        public ApiErrorCode SaveErrorCode { get; }
    }
}
