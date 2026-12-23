using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Outgame.Shop
{
    // 통이 꽉 찬 뒤의 승급 상점: 골드를 내고 가장 낮은 등급 주사위부터 한 단계씩 올린다(RankUp.TopDiceId까지).
    // 가격 단계는 저장하지 않고 지금 보유 주사위에서 계산한다: 모든 주사위가 시작 주사위였다면 지금까지 한 승급 수.
    public sealed class DiceRankUpManager : IQuantityShop, IDisposable
    {
        private readonly GameState _state;
        private readonly RankUpSettings _rankUp;
        private readonly int _maxDiceCount;
        private readonly DiceRankLadder _rankLadder;
        private readonly int _stepsPerStartDice;
        private readonly ShopQuantitySelection _quantitySelection = new ShopQuantitySelection();

        public DiceRankUpManager(GameState state, DiceTable diceTable, BalanceTable balance)
        {
            _state = state;
            _rankUp = balance.RankUp;
            _maxDiceCount = balance.MaxDiceCount;
            HashSet<string> ladderDiceIds = CollectLadderDiceIds(diceTable, balance.StartDiceId, _rankUp.TopDiceId);
            _rankLadder = new DiceRankLadder(diceTable, dice => ladderDiceIds.Contains(dice.Id));
            _stepsPerStartDice = _rankLadder.CountStepsToTop(balance.StartDiceId);

            _state.OnGoldChanged += NotifyQuoteChangedByGold;
            _state.OnDiceCountChanged += NotifyQuoteChangedByDiceCount;
        }

        public event Action<ShopQuote> OnQuoteChanged;

        public bool IsOpen
        {
            get { return _state.TotalDiceCount >= _maxDiceCount; }
        }

        public ShopQuote CreateQuote()
        {
            int remainingPromotions = _rankLadder.CountRemainingPromotions(_state.DiceCountsById);
            if (!IsOpen || remainingPromotions <= 0)
            {
                return new ShopQuote(0, 0, canAfford: false);
            }

            int promotedSteps = Math.Max(0, (_state.TotalDiceCount * _stepsPerStartDice) - remainingPromotions);
            int quantity = _quantitySelection.ResolveQuantity(
                remainingPromotions,
                () => EconomyCalculator.CalculateAffordableRankUpCount(promotedSteps, _state.Gold, remainingPromotions, _rankUp));
            double totalPrice = EconomyCalculator.CalculateRankUpBatchPrice(promotedSteps, quantity, _rankUp);
            return new ShopQuote(quantity, totalPrice, totalPrice <= _state.Gold);
        }

        public void SelectQuantity(int quantity)
        {
            _quantitySelection.Select(quantity);
            NotifyQuoteChanged();
        }

        public void StepQuantity(int quantityDelta)
        {
            SelectQuantity(CreateQuote().Quantity + quantityDelta);
        }

        public void SelectMax()
        {
            _quantitySelection.SelectMax();
            NotifyQuoteChanged();
        }

        public void Purchase(ShopQuote quote)
        {
            List<DicePromotion> promotions = _rankLadder.PlanPromotions(quote.Quantity, _state.DiceCountsById);
            _state.ApplyDiceRankUpPurchase(quote.TotalPrice, promotions);
        }

        public void Dispose()
        {
            _state.OnGoldChanged -= NotifyQuoteChangedByGold;
            _state.OnDiceCountChanged -= NotifyQuoteChangedByDiceCount;
        }

        private static HashSet<string> CollectLadderDiceIds(DiceTable diceTable, string startDiceId, string topDiceId)
        {
            List<string> ladderIds = diceTable.ListRankLadderIds(startDiceId);
            int topIndex = ladderIds.IndexOf(topDiceId);
            return new HashSet<string>(ladderIds.GetRange(0, topIndex + 1));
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
