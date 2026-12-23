using System.Threading.Tasks;
using Game.Common;
using Game.Core;
using Game.Outgame.Shop;
using Game.Outgame.UserData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 수량을 골라 사는 상점 화면. 주사위 구매 패널과 승급 패널이 같은 화면을 쓰고, 다 산 뒤 문구만 다르다(FULL / MAX RANK).
    public sealed class DiceShopView : ViewBase
    {
        private const int QuantityStep = 1;
        private const int SingleQuantity = 1;
        private const int TenQuantity = 10;

        [SerializeField] private Button _decreaseButton;
        [SerializeField] private Button _increaseButton;
        [SerializeField] private Button _singleButton;
        [SerializeField] private Button _tenButton;
        [SerializeField] private Button _maxButton;
        [SerializeField] private Button _buyButton;
        [SerializeField] private UnaffordablePress _unaffordablePress;
        [SerializeField] private TMP_Text _quantityText;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private TimedStatusText _statusText;
        [SerializeField] private string _soldOutLabel = "FULL";
        [SerializeField] private Color _affordablePriceColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _unaffordablePriceColor = new Color(1f, 0.25f, 0.25f);

        private IQuantityShop _shop;
        private PurchaseFromShopUseCase _purchaseUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private ShopQuote _shownQuote;

        public void Construct(
            IQuantityShop shop,
            PurchaseFromShopUseCase purchaseUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _shop = shop;
            _purchaseUseCase = purchaseUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _decreaseButton.onClick.AddListener(DecreaseQuantity);
            _increaseButton.onClick.AddListener(IncreaseQuantity);
            _singleButton.onClick.AddListener(SelectSingle);
            _tenButton.onClick.AddListener(SelectTen);
            _maxButton.onClick.AddListener(SelectMax);
            _buyButton.onClick.AddListener(PurchaseSelected);
            _shop.OnQuoteChanged += RenderQuote;
            _saveAfterPurchaseUseCase.OnSavingChanged += RenderPurchasing;
            RenderQuote(_shop.CreateQuote());
        }

        protected override void Unsubscribe()
        {
            _decreaseButton.onClick.RemoveListener(DecreaseQuantity);
            _increaseButton.onClick.RemoveListener(IncreaseQuantity);
            _singleButton.onClick.RemoveListener(SelectSingle);
            _tenButton.onClick.RemoveListener(SelectTen);
            _maxButton.onClick.RemoveListener(SelectMax);
            _buyButton.onClick.RemoveListener(PurchaseSelected);
            _shop.OnQuoteChanged -= RenderQuote;
            _saveAfterPurchaseUseCase.OnSavingChanged -= RenderPurchasing;
        }

        private void DecreaseQuantity()
        {
            _shop.StepQuantity(-QuantityStep);
        }

        private void IncreaseQuantity()
        {
            _shop.StepQuantity(QuantityStep);
        }

        private void SelectSingle()
        {
            _shop.SelectQuantity(SingleQuantity);
        }

        private void SelectTen()
        {
            _shop.SelectQuantity(TenQuantity);
        }

        private void SelectMax()
        {
            _shop.SelectMax();
        }

        private void PurchaseSelected()
        {
            PurchaseAndReportAsync().Forget();
        }

        private async Task PurchaseAndReportAsync()
        {
            ShopPurchaseResult result = await _purchaseUseCase.PurchaseSelectedQuantityAsync(destroyCancellationToken);
            if (result.Status == ShopPurchaseStatus.PurchasedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }

        private void RenderQuote(ShopQuote quote)
        {
            _shownQuote = quote;
            bool isSoldOut = quote.Quantity <= 0;
            _quantityText.text = isSoldOut ? _soldOutLabel : "x" + quote.Quantity;
            _priceText.text = isSoldOut ? "-" : NumberFormatter.Format(quote.TotalPrice);
            _priceText.color = quote.CanAfford ? _affordablePriceColor : _unaffordablePriceColor;
            _unaffordablePress.IsUnaffordable = !isSoldOut && !quote.CanAfford;
            RenderPurchasing(_saveAfterPurchaseUseCase.IsSaving);
        }

        private void RenderPurchasing(bool isPurchasing)
        {
            _buyButton.interactable = _shownQuote.CanAfford && !isPurchasing;
        }
    }
}
