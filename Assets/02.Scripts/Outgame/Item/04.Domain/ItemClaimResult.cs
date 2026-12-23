using Game.Network;

namespace Game.Outgame.Item
{
    public readonly struct ItemClaimResult
    {
        public ItemClaimResult(ItemClaimStatus status, ApiErrorCode saveErrorCode = ApiErrorCode.None)
        {
            Status = status;
            SaveErrorCode = saveErrorCode;
        }

        public ItemClaimStatus Status { get; }

        public ApiErrorCode SaveErrorCode { get; }
    }
}
