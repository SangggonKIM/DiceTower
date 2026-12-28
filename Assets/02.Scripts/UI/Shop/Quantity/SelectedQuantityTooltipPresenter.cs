using Game.Common;
using Game.Outgame.Shop;
using UnityEngine;

namespace Game.UI
{
    // 수량 도미노에 마우스를 올리면 지금 고른 주사위 수를 보이고, 올려 둔 채 수량이 바뀌면 따라 바꾼다.
    public sealed class SelectedQuantityTooltipPresenter : ViewBase
    {
        [SerializeField] private HoverArea _dominoArea;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _lightColor = Color.yellow;
        [Tooltip("설명에 들어갈 행동. 예: 구매, 승급")]
        [SerializeField] private string _purchaseWord = "구매";

        private IQuantityShop _shop;
        private int _shownQuantity;

        public void Construct(IQuantityShop shop)
        {
            _shop = shop;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _dominoArea.OnHoverChanged += ShowOrHide;
            _shop.OnQuoteChanged += Refresh;
        }

        protected override void Unsubscribe()
        {
            _dominoArea.OnHoverChanged -= ShowOrHide;
            _shop.OnQuoteChanged -= Refresh;
            _tooltip.Hide();
        }

        private void ShowOrHide()
        {
            if (_dominoArea.IsHovered)
            {
                _shownQuantity = _shop.CreateQuote().Quantity;
                _tooltip.Show(DescribeQuantity(), DescribePurchase(), _lightColor, _dominoArea.Rect);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        // 견적은 골드가 바뀔 때마다 다시 온다. 수량이 그대로면 글자를 건드리지 않는다.
        private void Refresh(ShopQuote quote)
        {
            if (!_dominoArea.IsHovered || quote.Quantity == _shownQuantity)
            {
                return;
            }

            _shownQuantity = quote.Quantity;
            _tooltip.ReplaceText(DescribeQuantity(), DescribePurchase());
        }

        private string DescribeQuantity()
        {
            return $"주사위 {_shownQuantity}개";
        }

        private string DescribePurchase()
        {
            return $"이번에 {_purchaseWord}할 주사위 수";
        }
    }
}
