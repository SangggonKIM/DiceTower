using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Outgame.Upgrade
{
    // 강화별 현재 레벨·다음 비용·구매 가능 여부를 계산한다. 골드나 강화 레벨이 바뀌면 다시 알린다.
    public sealed class UpgradeManager : IDisposable
    {
        private readonly GameState _state;
        private readonly UpgradeRow[] _upgrades;

        public UpgradeManager(GameState state, UpgradeTable upgradeTable)
        {
            _state = state;
            _upgrades = upgradeTable.Upgrades;

            _state.OnGoldChanged += NotifyQuotesChangedByGold;
            _state.OnUpgradeLevelChanged += NotifyQuotesChangedByLevel;
        }

        public event Action OnQuotesChanged;

        public IReadOnlyList<UpgradeRow> Upgrades
        {
            get { return _upgrades; }
        }

        public UpgradeQuote CreateQuote(string upgradeId)
        {
            UpgradeRow upgrade = FindUpgrade(upgradeId);
            int level = _state.GetUpgradeLevel(upgradeId);
            bool isMaxLevel = level >= upgrade.MaxLevel;
            double cost = isMaxLevel ? 0 : CalculateUpgradeCost(upgrade, level);
            return new UpgradeQuote(upgrade, level, cost, isMaxLevel, !isMaxLevel && cost <= _state.Gold);
        }

        public void PurchaseUpgrade(UpgradeQuote quote)
        {
            if (!quote.CanPurchase)
            {
                throw new InvalidOperationException($"구매할 수 없는 강화: {quote.Upgrade.Id} (Lv{quote.Level})");
            }

            _state.ApplyUpgradePurchase(quote.Upgrade.Id, quote.Cost);
        }

        public void Dispose()
        {
            _state.OnGoldChanged -= NotifyQuotesChangedByGold;
            _state.OnUpgradeLevelChanged -= NotifyQuotesChangedByLevel;
        }

        // 기획서 10절: 비용 = ceil(기본 × 증가율^레벨)
        private static double CalculateUpgradeCost(UpgradeRow upgrade, int level)
        {
            return Math.Ceiling(upgrade.BaseCost * Math.Pow(upgrade.Growth, level));
        }

        private UpgradeRow FindUpgrade(string upgradeId)
        {
            foreach (UpgradeRow upgrade in _upgrades)
            {
                if (upgrade.Id == upgradeId)
                {
                    return upgrade;
                }
            }

            throw new ArgumentException($"UpgradeTable에 없는 강화: {upgradeId}");
        }

        private void NotifyQuotesChangedByGold(double gold)
        {
            OnQuotesChanged?.Invoke();
        }

        private void NotifyQuotesChangedByLevel(string upgradeId, int level)
        {
            OnQuotesChanged?.Invoke();
        }
    }
}
