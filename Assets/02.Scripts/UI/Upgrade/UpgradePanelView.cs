using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Common;
using Game.Data;
using Game.Outgame.Upgrade;
using Game.Outgame.UserData;
using UnityEngine;

namespace Game.UI
{
    // 기획서 10절 강화 목록. 줄은 UpgradeTable 행 수만큼 만든다(테이블에 강화를 추가해도 씬을 고치지 않게).
    public sealed class UpgradePanelView : ViewBase
    {
        [SerializeField] private UpgradeRowView _rowPrefab;
        [SerializeField] private Transform _rowParent;
        [SerializeField] private TimedStatusText _statusText;

        private readonly List<UpgradeRowView> _rows = new List<UpgradeRowView>();
        private readonly List<string> _rowUpgradeIds = new List<string>();
        private UpgradeManager _upgradeManager;
        private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;

        public void Construct(
            UpgradeManager upgradeManager,
            PurchaseUpgradeUseCase purchaseUpgradeUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _upgradeManager = upgradeManager;
            _purchaseUpgradeUseCase = purchaseUpgradeUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            CreateRows();
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _upgradeManager.OnQuotesChanged += RenderRows;
            _saveAfterPurchaseUseCase.OnSavingChanged += RenderRowsBySaving;
            RenderRows();
        }

        protected override void Unsubscribe()
        {
            _upgradeManager.OnQuotesChanged -= RenderRows;
            _saveAfterPurchaseUseCase.OnSavingChanged -= RenderRowsBySaving;
        }

        private void CreateRows()
        {
            foreach (UpgradeRow upgrade in _upgradeManager.Upgrades)
            {
                UpgradeRowView row = Instantiate(_rowPrefab, _rowParent); // allow-instantiate: 화면을 만들 때 한 번만 만든다
                row.Bind(upgrade, PurchaseUpgrade);
                _rows.Add(row);
                _rowUpgradeIds.Add(upgrade.Id);
            }
        }

        private void RenderRowsBySaving(bool isSaving)
        {
            RenderRows();
        }

        private void RenderRows()
        {
            bool isSaving = _saveAfterPurchaseUseCase.IsSaving;
            for (int rowIndex = 0; rowIndex < _rows.Count; rowIndex++)
            {
                _rows[rowIndex].Render(_upgradeManager.CreateQuote(_rowUpgradeIds[rowIndex]), isSaving);
            }
        }

        private void PurchaseUpgrade(string upgradeId)
        {
            PurchaseAndReportAsync(upgradeId).Forget();
        }

        private async Task PurchaseAndReportAsync(string upgradeId)
        {
            UpgradePurchaseResult result = await _purchaseUpgradeUseCase.PurchaseUpgradeAsync(upgradeId, destroyCancellationToken);
            if (result.Status == UpgradePurchaseStatus.PurchasedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }
    }
}
