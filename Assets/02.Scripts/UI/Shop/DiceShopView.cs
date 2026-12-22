using System.Threading.Tasks;
using Game.Common;
using Game.Core;
using Game.Outgame.Shop;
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
        private const string SaveFailedMessage = "저장 실패! 잠시 후 자동으로 다시 저장합니다";
        private const float StatusMessageSeconds = 4f;

        [SerializeField] private Button _decreaseButton;
        [SerializeField] private Button _increaseButton;
        [SerializeField] private Button _singleButton;
        [SerializeField] private Button _tenButton;
        [SerializeField] private Button _maxButton;
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _quantityText;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private Color _affordablePriceColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _unaffordablePriceColor = new Color(1f, 0.25f, 0.25f);

        private DiceShopManager _shopManager;
        private PurchaseDiceUseCase _purchaseDiceUseCase;
        private DicePurchaseQuote _shownQuote;
        private float _statusHideTime;

        public void Construct(DiceShopManager shopManager, PurchaseDiceUseCase purchaseDiceUseCase)
        {
            _shopManager = shopManager;
            _purchaseDiceUseCase = purchaseDiceUseCase;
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
            _purchaseDiceUseCase.OnPurchasingChanged += RenderPurchasing;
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
            _purchaseDiceUseCase.OnPurchasingChanged -= RenderPurchasing;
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

        private void Update()
        {
            if (_statusText.gameObject.activeSelf && Time.unscaledTime >= _statusHideTime)
            {
                _statusText.gameObject.SetActive(false);
            }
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
                ShowStatus(SaveFailedMessage);
            }
        }

        private void ShowStatus(string message)
        {
            _statusText.text = message;
            _statusText.gameObject.SetActive(true);
            _statusHideTime = Time.unscaledTime + StatusMessageSeconds;
        }

        private void RenderQuote(DicePurchaseQuote quote)
        {
            _shownQuote = quote;
            bool isTubFull = quote.Quantity <= 0;
            _quantityText.text = isTubFull ? FullTubLabel : "x" + quote.Quantity;
            _priceText.text = isTubFull ? "-" : NumberFormatter.Format(quote.TotalPrice);
            _priceText.color = quote.CanAfford ? _affordablePriceColor : _unaffordablePriceColor;
            RenderPurchasing(_purchaseDiceUseCase.IsPurchasing);
        }

        private void RenderPurchasing(bool isPurchasing)
        {
            _buyButton.interactable = _shownQuote.CanAfford && !isPurchasing;
        }
    }
}
