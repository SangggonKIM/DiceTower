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
        private const string SoldOutPrice = "-";

        [SerializeField] private Button _decreaseButton;
        [SerializeField] private Button _increaseButton;
        [SerializeField] private Button _resetButton;
        [SerializeField] private Button _addTenButton;
        [SerializeField] private Button _maxButton;
        [SerializeField] private Button _buyButton;
        [SerializeField] private CoinBuyButtonView _coinButton;
        [SerializeField] private DiceQuantityView _quantityDominoes;
        [SerializeField] private QuantityRaiseEffects _quantityRaiseEffects;
        [SerializeField] private TMP_Text _soldOutText;
        [SerializeField] private TimedStatusText _statusText;
        [SerializeField] private string _soldOutLabel = "FULL";

        private IQuantityShop _shop;
        private PurchaseFromShopUseCase _purchaseUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private ShopQuote _shownQuote;
        private int _waitingPurchaseCount;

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
            _buyButton.onClick.AddListener(RequestPurchase);
            _shop.OnQuoteChanged += RenderQuote;
            RenderQuote(_shop.CreateQuote());
        }

        protected override void Unsubscribe()
        {
            _decreaseButton.onClick.RemoveListener(DecreaseQuantity);
            _increaseButton.onClick.RemoveListener(IncreaseQuantity);
            _resetButton.onClick.RemoveListener(ResetQuantity);
            _addTenButton.onClick.RemoveListener(AddTen);
            _maxButton.onClick.RemoveListener(SelectMax);
            _buyButton.onClick.RemoveListener(RequestPurchase);
            _shop.OnQuoteChanged -= RenderQuote;
            _waitingPurchaseCount = 0;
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

        // 산 직후 저장하는 동안에는 UseCase가 구매를 받지 않는다. 그 사이에 누른 횟수를 세어 두었다가 저장이 끝나는 대로 이어서 산다.
        private void RequestPurchase()
        {
            _waitingPurchaseCount++;
            PurchaseWaiting();
        }

        private void Update()
        {
            PurchaseWaiting();
        }

        private void PurchaseWaiting()
        {
            if (_waitingPurchaseCount == 0 || _saveAfterPurchaseUseCase.IsSaving)
            {
                return;
            }

            _waitingPurchaseCount--;
            if (_shownQuote.CanAfford)
            {
                PurchaseSelected();
            }
            else
            {
                _waitingPurchaseCount = 0;
            }
        }

        // 지급은 저장을 기다리기 전에 끝나므로, 돌아온 작업이 거절로 끝나 있지 않으면 산 것이다.
        private void PurchaseSelected()
        {
            int quantity = _shownQuote.Quantity;
            string previousPrice = _coinButton.PriceText;
            Task<ShopPurchaseResult> purchasing = _purchaseUseCase.PurchaseSelectedQuantityAsync(destroyCancellationToken);
            if (!IsRejected(purchasing))
            {
                _coinButton.PlayPurchase(quantity, previousPrice);
            }

            ReportSaveFailureAsync(purchasing).Forget();
        }

        private static bool IsRejected(Task<ShopPurchaseResult> purchasing)
        {
            return purchasing.Status == TaskStatus.RanToCompletion
                && (purchasing.Result.Status == ShopPurchaseStatus.AlreadyPurchasing || purchasing.Result.Status == ShopPurchaseStatus.NotAffordable);
        }

        private async Task ReportSaveFailureAsync(Task<ShopPurchaseResult> purchasing)
        {
            ShopPurchaseResult result = await purchasing;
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
            _buyButton.interactable = quote.CanAfford;
            _coinButton.Render(
                isSoldOut ? CoinButtonState.SoldOut : quote.CanAfford ? CoinButtonState.Affordable : CoinButtonState.Unaffordable,
                isSoldOut ? SoldOutPrice : NumberFormatter.Format(quote.TotalPrice));
        }
    }
}
