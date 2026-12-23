using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Item
{
    // 확인(보상·선택·저장 중) → 아이템 받기(넣기/교체/포기) → 바로 저장.
    public sealed class ClaimItemUseCase
    {
        private readonly ItemManager _itemManager;
        private readonly SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public ClaimItemUseCase(ItemManager itemManager, SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _itemManager = itemManager;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
        }

        public async Task<ItemClaimResult> ClaimItemAsync(ItemClaim claim, CancellationToken cancellationToken)
        {
            if (_saveAfterPurchaseUseCase.IsSaving)
            {
                return new ItemClaimResult(ItemClaimStatus.AlreadySaving);
            }

            if (_itemManager.CurrentReward == null)
            {
                return new ItemClaimResult(ItemClaimStatus.NoReward);
            }

            if (!_itemManager.CanClaim(claim))
            {
                return new ItemClaimResult(ItemClaimStatus.InvalidChoice);
            }

            _itemManager.Claim(claim);

            ApiResult saveResult = await _saveAfterPurchaseUseCase.SaveAfterPurchaseAsync(cancellationToken);
            return saveResult.IsSuccess
                ? new ItemClaimResult(ItemClaimStatus.Claimed)
                : new ItemClaimResult(ItemClaimStatus.ClaimedButSaveFailed, saveResult.ErrorCode);
        }
    }
}
