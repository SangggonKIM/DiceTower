using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Outgame.Shop
{
    // 구매 수량 선택(1씩, x1, x10, MAX)과 그 수량의 가격·구매 가능 여부를 계산한다. 골드나 보유 수가 바뀌면 다시 알린다.
    public sealed class DiceShopManager : IDisposable
    {
        private const int MinQuantity = 1;

        private readonly GameState _state;
        private readonly DicePriceSettings _price;
        private readonly int _maxDiceCount;
        private readonly DiceKindRoller _kindRoller;
        private readonly IItemModifierSource _itemModifierSource;

        private int _selectedQuantity = MinQuantity;
        private bool _isMaxSelected;

        public DiceShopManager(GameState state, BalanceTable balance, DiceKindRoller kindRoller, IItemModifierSource itemModifierSource)
        {
            _itemModifierSource = itemModifierSource;
            _state = state;
            _price = balance.DicePrice;
            _maxDiceCount = balance.MaxDiceCount;
            _kindRoller = kindRoller;

            _state.OnGoldChanged += NotifyQuoteChangedByGold;
            _state.OnDiceCountChanged += NotifyQuoteChangedByDiceCount;
            _state.OnItemsChanged += NotifyQuoteChanged;
        }

        public event Action<DicePurchaseQuote> OnQuoteChanged;

        public DicePurchaseQuote CreateQuote()
        {
            int ownedDiceCount = _state.TotalDiceCount;
            int remainingRoom = _maxDiceCount - ownedDiceCount;
            if (remainingRoom <= 0)
            {
                return new DicePurchaseQuote(0, 0, canAfford: false);
            }

            double priceMultiplier = _itemModifierSource.CalculateModifiers().DicePriceMultiplier;
            int quantity = _isMaxSelected
                ? Math.Max(MinQuantity, EconomyCalculator.CalculateAffordableDiceCount(ownedDiceCount, _state.Gold, remainingRoom, _price, priceMultiplier))
                : Math.Min(_selectedQuantity, remainingRoom);
            double totalPrice = EconomyCalculator.CalculateDiceBatchPrice(ownedDiceCount, quantity, _price, priceMultiplier);
            return new DicePurchaseQuote(quantity, totalPrice, totalPrice <= _state.Gold);
        }

        public void SelectQuantity(int quantity)
        {
            _isMaxSelected = false;
            _selectedQuantity = Math.Max(MinQuantity, quantity);
            NotifyQuoteChanged();
        }

        public void StepQuantity(int quantityDelta)
        {
            SelectQuantity(CreateQuote().Quantity + quantityDelta);
        }

        public void SelectMax()
        {
            _isMaxSelected = true;
            NotifyQuoteChanged();
        }

        public IReadOnlyList<string> PurchaseDice(DicePurchaseQuote quote)
        {
            List<string> purchasedDiceIds = _kindRoller.RollDiceIds(quote.Quantity);
            _state.ApplyDicePurchase(quote.TotalPrice, purchasedDiceIds);
            return purchasedDiceIds;
        }

        public void Dispose()
        {
            _state.OnGoldChanged -= NotifyQuoteChangedByGold;
            _state.OnDiceCountChanged -= NotifyQuoteChangedByDiceCount;
            _state.OnItemsChanged -= NotifyQuoteChanged;
        }

        private void NotifyQuoteChangedByGold(double gold)
        {
            NotifyQuoteChanged();
        }

        private void NotifyQuoteChangedByDiceCount(int totalDiceCount)
        {
            NotifyQuoteChanged();
        }

        private void NotifyQuoteChanged()
        {
            OnQuoteChanged?.Invoke(CreateQuote());
        }
    }
}
