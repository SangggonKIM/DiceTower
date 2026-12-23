using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.UserData;

namespace Game.Outgame.Upgrade
{
    // 확인(최대 레벨·골드) → 차감과 레벨업 → 바로 저장.
    public sealed class PurchaseUpgradeUseCase
    {
        private readonly UpgradeManager _upgradeManager;
        private readonly SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public PurchaseUpgradeUseCase(UpgradeManager upgradeManager, SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _upgradeManager = upgradeManager;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
        }

        public async Task<UpgradePurchaseResult> PurchaseUpgradeAsync(string upgradeId, CancellationToken cancellationToken)
        {
            if (_saveAfterPurchaseUseCase.IsSaving)
            {
                return new UpgradePurchaseResult(UpgradePurchaseStatus.AlreadyPurchasing);
            }

            UpgradeQuote quote = _upgradeManager.CreateQuote(upgradeId);
            if (quote.IsMaxLevel)
            {
                return new UpgradePurchaseResult(UpgradePurchaseStatus.MaxLevel);
            }

            if (!quote.CanAfford)
            {
                return new UpgradePurchaseResult(UpgradePurchaseStatus.NotAffordable);
            }

            _upgradeManager.PurchaseUpgrade(quote);

            ApiResult saveResult = await _saveAfterPurchaseUseCase.SaveAfterPurchaseAsync(cancellationToken);
            return saveResult.IsSuccess
                ? new UpgradePurchaseResult(UpgradePurchaseStatus.Purchased)
                : new UpgradePurchaseResult(UpgradePurchaseStatus.PurchasedButSaveFailed, saveResult.ErrorCode);
        }
    }
}
