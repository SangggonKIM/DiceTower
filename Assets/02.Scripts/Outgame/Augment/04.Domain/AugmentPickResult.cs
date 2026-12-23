using Game.Network;

namespace Game.Outgame.Augment
{
    public readonly struct AugmentPickResult
    {
        public AugmentPickResult(AugmentPickStatus status, ApiErrorCode saveErrorCode = ApiErrorCode.None)
        {
            Status = status;
            SaveErrorCode = saveErrorCode;
        }

        public AugmentPickStatus Status { get; }

        public ApiErrorCode SaveErrorCode { get; }
    }
}
