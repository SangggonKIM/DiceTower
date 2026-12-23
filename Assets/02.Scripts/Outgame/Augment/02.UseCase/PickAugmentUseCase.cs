using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Augment
{
    // 확인(선택지·저장 중) → 증강 추가 → 바로 저장.
    public sealed class PickAugmentUseCase
    {
        private readonly AugmentManager _augmentManager;
        private readonly SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public PickAugmentUseCase(AugmentManager augmentManager, SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _augmentManager = augmentManager;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
        }

        public async Task<AugmentPickResult> PickAugmentAsync(int choiceIndex, CancellationToken cancellationToken)
        {
            if (_saveAfterPurchaseUseCase.IsSaving)
            {
                return new AugmentPickResult(AugmentPickStatus.AlreadySaving);
            }

            AugmentOffer offer = _augmentManager.CurrentOffer;
            if (offer == null || choiceIndex < 0 || choiceIndex >= offer.Choices.Count)
            {
                return new AugmentPickResult(AugmentPickStatus.NoOffer);
            }

            _augmentManager.PickAugment(choiceIndex);

            ApiResult saveResult = await _saveAfterPurchaseUseCase.SaveAfterPurchaseAsync(cancellationToken);
            return saveResult.IsSuccess
                ? new AugmentPickResult(AugmentPickStatus.Picked)
                : new AugmentPickResult(AugmentPickStatus.PickedButSaveFailed, saveResult.ErrorCode);
        }
    }
}
