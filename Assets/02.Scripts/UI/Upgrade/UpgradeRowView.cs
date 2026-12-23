using System;
using Game.Core;
using Game.Data;
using Game.Outgame.Upgrade;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 강화 한 줄. 구독은 UpgradePanelView가 맡고, 이 줄은 받은 견적을 그리기만 한다.
    public sealed class UpgradeRowView : MonoBehaviour
    {
        private const string MaxLevelLabel = "MAX";

        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private TMP_Text _costText;
        [SerializeField] private Button _buyButton;
        [SerializeField] private UnaffordablePress _unaffordablePress;
        [SerializeField] private Color _affordableCostColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _unaffordableCostColor = new Color(1f, 0.25f, 0.25f);
        [SerializeField] private Color _maxLevelCostColor = new Color(0f, 0.94f, 1f);

        private string _upgradeId;
        private Action<string> _purchaseUpgrade;

        public void Bind(UpgradeRow upgrade, Action<string> purchaseUpgrade)
        {
            _upgradeId = upgrade.Id;
            _purchaseUpgrade = purchaseUpgrade;
            _nameText.text = upgrade.Name;
            _descriptionText.text = upgrade.Description;
            _buyButton.onClick.AddListener(PurchaseUpgrade);
        }

        public void Render(UpgradeQuote quote, bool isSaving)
        {
            _levelText.text = "Lv " + quote.Level + "/" + quote.Upgrade.MaxLevel;
            _costText.text = quote.IsMaxLevel ? MaxLevelLabel : NumberFormatter.Format(quote.Cost);
            _costText.color = quote.IsMaxLevel ? _maxLevelCostColor : quote.CanAfford ? _affordableCostColor : _unaffordableCostColor;
            _buyButton.interactable = quote.CanPurchase && !isSaving;
            _unaffordablePress.IsUnaffordable = !quote.IsMaxLevel && !quote.CanAfford;
        }

        private void PurchaseUpgrade()
        {
            _purchaseUpgrade(_upgradeId);
        }

        private void OnDestroy()
        {
            _buyButton.onClick.RemoveListener(PurchaseUpgrade);
        }
    }
}
