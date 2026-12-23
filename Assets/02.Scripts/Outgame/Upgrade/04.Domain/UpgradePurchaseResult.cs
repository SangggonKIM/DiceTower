using Game.Network;

namespace Game.Outgame.Upgrade
{
    public readonly struct UpgradePurchaseResult
    {
        public UpgradePurchaseResult(UpgradePurchaseStatus status, ApiErrorCode saveErrorCode = ApiErrorCode.None)
        {
            Status = status;
            SaveErrorCode = saveErrorCode;
        }

        public UpgradePurchaseStatus Status { get; }

        public ApiErrorCode SaveErrorCode { get; }
    }
}
