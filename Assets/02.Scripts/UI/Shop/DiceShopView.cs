using System;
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
        private const int InitialQuantity = 1;
        private const int QuantityStep = 1;
        private const int LargeQuantityStep = 10;

        [SerializeField] private Button _decreaseButton;
        [SerializeField] private Button _increaseButton;
        [SerializeField] private Button _resetButton;
        [SerializeField] private Button _addTenButton;
        [SerializeField] private Button _maxButton;
        [SerializeField] private Button _buyButton;
        [SerializeField] private UnaffordablePress _unaffordablePress;
        [SerializeField] private DiceQuantityView _quantityDominoes;
        [SerializeField] private QuantityRaiseEffects _quantityRaiseEffects;
        [SerializeField] private TMP_Text _soldOutText;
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
            _resetButton.onClick.AddListener(ResetQuantity);
            _addTenButton.onClick.AddListener(AddTen);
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
            _resetButton.onClick.RemoveListener(ResetQuantity);
            _addTenButton.onClick.RemoveListener(AddTen);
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
            RaiseQuantity(() => _shop.StepQuantity(QuantityStep));
        }

        private void ResetQuantity()
        {
            _shop.SelectQuantity(InitialQuantity);
        }

        private void AddTen()
        {
            RaiseQuantity(() => _shop.StepQuantity(LargeQuantityStep));
        }

        private void SelectMax()
        {
            RaiseQuantity(_shop.SelectMax);
        }

        // MAX를 고른 뒤에는 골드를 벌 때마다 수량이 저절로 늘어난다. 그때는 흔들지 않도록 버튼을 누른 순간만 비교한다.
        private void RaiseQuantity(Action selectQuantity)
        {
            int previousQuantity = _shownQuote.Quantity;
            selectQuantity();
            if (_shownQuote.Quantity > previousQuantity)
            {
                _quantityRaiseEffects.Play(previousQuantity, _shownQuote.Quantity);
            }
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
            _quantityDominoes.gameObject.SetActive(!isSoldOut);
            _quantityDominoes.ShowQuantity(quote.Quantity);
            _soldOutText.text = isSoldOut ? _soldOutLabel : string.Empty;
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
