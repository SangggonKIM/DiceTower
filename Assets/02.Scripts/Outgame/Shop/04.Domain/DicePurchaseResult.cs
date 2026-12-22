using Game.Network;

namespace Game.Outgame.Shop
{
    public readonly struct DicePurchaseResult
    {
        public DicePurchaseResult(DicePurchaseStatus status, ApiErrorCode saveErrorCode = ApiErrorCode.None)
        {
            Status = status;
            SaveErrorCode = saveErrorCode;
        }

        public DicePurchaseStatus Status { get; }

        public ApiErrorCode SaveErrorCode { get; }
    }
}
