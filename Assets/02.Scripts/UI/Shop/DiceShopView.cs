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
    public sealed class DiceShopView : ViewBase
    {
        private const int QuantityStep = 1;
        private const int SingleQuantity = 1;
        private const int TenQuantity = 10;
        private const string FullTubLabel = "FULL";

        [SerializeField] private Button _decreaseButton;
        [SerializeField] private Button _increaseButton;
        [SerializeField] private Button _singleButton;
        [SerializeField] private Button _tenButton;
        [SerializeField] private Button _maxButton;
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _quantityText;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private TimedStatusText _statusText;
        [SerializeField] private Color _affordablePriceColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _unaffordablePriceColor = new Color(1f, 0.25f, 0.25f);

        private DiceShopManager _shopManager;
        private PurchaseDiceUseCase _purchaseDiceUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private DicePurchaseQuote _shownQuote;

        public void Construct(
            DiceShopManager shopManager,
            PurchaseDiceUseCase purchaseDiceUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase)
        {
            _shopManager = shopManager;
            _purchaseDiceUseCase = purchaseDiceUseCase;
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
            _buyButton.onClick.AddListener(PurchaseSelectedDice);
            _shopManager.OnQuoteChanged += RenderQuote;
            _saveAfterPurchaseUseCase.OnSavingChanged += RenderPurchasing;
            RenderQuote(_shopManager.CreateQuote());
        }

        protected override void Unsubscribe()
        {
            _decreaseButton.onClick.RemoveListener(DecreaseQuantity);
            _increaseButton.onClick.RemoveListener(IncreaseQuantity);
            _singleButton.onClick.RemoveListener(SelectSingle);
            _tenButton.onClick.RemoveListener(SelectTen);
            _maxButton.onClick.RemoveListener(SelectMax);
            _buyButton.onClick.RemoveListener(PurchaseSelectedDice);
            _shopManager.OnQuoteChanged -= RenderQuote;
            _saveAfterPurchaseUseCase.OnSavingChanged -= RenderPurchasing;
        }

        private void DecreaseQuantity()
        {
            _shopManager.StepQuantity(-QuantityStep);
        }

        private void IncreaseQuantity()
        {
            _shopManager.StepQuantity(QuantityStep);
        }

        private void SelectSingle()
        {
            _shopManager.SelectQuantity(SingleQuantity);
        }

        private void SelectTen()
        {
            _shopManager.SelectQuantity(TenQuantity);
        }

        private void SelectMax()
        {
            _shopManager.SelectMax();
        }

        private void PurchaseSelectedDice()
        {
            PurchaseAndReportAsync().Forget();
        }

        private async Task PurchaseAndReportAsync()
        {
            DicePurchaseResult result = await _purchaseDiceUseCase.PurchaseSelectedDiceAsync(destroyCancellationToken);
            if (result.Status == DicePurchaseStatus.PurchasedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }

        private void RenderQuote(DicePurchaseQuote quote)
        {
            _shownQuote = quote;
            bool isTubFull = quote.Quantity <= 0;
            _quantityText.text = isTubFull ? FullTubLabel : "x" + quote.Quantity;
            _priceText.text = isTubFull ? "-" : NumberFormatter.Format(quote.TotalPrice);
            _priceText.color = quote.CanAfford ? _affordablePriceColor : _unaffordablePriceColor;
            RenderPurchasing(_saveAfterPurchaseUseCase.IsSaving);
        }

        private void RenderPurchasing(bool isPurchasing)
        {
            _buyButton.interactable = _shownQuote.CanAfford && !isPurchasing;
        }
    }
}
