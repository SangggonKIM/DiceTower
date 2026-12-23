using Game.Common;
using Game.Outgame.Shop;
using UnityEngine;

namespace Game.UI
{
    // 통이 꽉 차면 주사위 구매 패널 자리에 승급 패널을 보인다.
    public sealed class ShopPanelSwitchView : ViewBase
    {
        [SerializeField] private GameObject _purchasePanel;
        [SerializeField] private GameObject _rankUpPanel;

        private DiceRankUpManager _rankUpManager;

        public void Construct(DiceRankUpManager rankUpManager)
        {
            _rankUpManager = rankUpManager;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rankUpManager.OnQuoteChanged += SwitchPanel;
            SwitchPanel(default);
        }

        protected override void Unsubscribe()
        {
            _rankUpManager.OnQuoteChanged -= SwitchPanel;
        }

        private void SwitchPanel(ShopQuote quote)
        {
            bool isRankUpOpen = _rankUpManager.IsOpen;
            _purchasePanel.SetActive(!isRankUpOpen);
            _rankUpPanel.SetActive(isRankUpOpen);
        }
    }
}
