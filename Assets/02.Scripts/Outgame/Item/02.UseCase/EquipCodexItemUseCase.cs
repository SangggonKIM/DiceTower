using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Item
{
    // 확인(저장 중·도감 완성·선택) → 도감 아이템 장착 → 바로 저장.
    public sealed class EquipCodexItemUseCase
    {
        private readonly ItemManager _itemManager;
        private readonly SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public EquipCodexItemUseCase(ItemManager itemManager, SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _itemManager = itemManager;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
        }

        public async Task<ItemClaimResult> EquipItemAsync(string itemId, int replacedSlot, CancellationToken cancellationToken)
        {
            if (_saveAfterPurchaseUseCase.IsSaving)
            {
                return new ItemClaimResult(ItemClaimStatus.AlreadySaving);
            }

            if (!_itemManager.CanEquipFromCodex(itemId, replacedSlot))
            {
                return new ItemClaimResult(ItemClaimStatus.InvalidChoice);
            }

            _itemManager.EquipFromCodex(itemId, replacedSlot);

            ApiResult saveResult = await _saveAfterPurchaseUseCase.SaveAfterPurchaseAsync(cancellationToken);
            return saveResult.IsSuccess
                ? new ItemClaimResult(ItemClaimStatus.Claimed)
                : new ItemClaimResult(ItemClaimStatus.ClaimedButSaveFailed, saveResult.ErrorCode);
        }
    }
}
