using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 19-1절: k번째 선물 상자 = 보유 주사위 round(GiftBaseDice × k^GiftExponent × TREASURE HUNTER 배율)개째 주사위.
    // 통 안 순서에서 그 번째 주사위(번호 = 개수 - 1)를 포장한다. 새 주사위는 순서 뒤에 붙으므로 기준을 넘긴 바로 그 주사위다.
    // 받은 상자 수만 저장하고, 이번 접속에서 연 주사위 번호는 기억해 두었다가 포장에서 뺀다.
    public sealed class GiftBoxService : IGiftBoxEvents, IGiftBoxOpener, IDisposable
    {
        private const int MinGiftDiceCount = 1;

        private readonly GameState _state;
        private readonly ItemTable _table;
        private readonly IItemModifierSource _itemModifierSource;
        private readonly int _claimedAtSessionStart;
        private readonly HashSet<int> _openedDieIndices = new HashSet<int>();
        private readonly List<int> _wrappedDieIndices = new List<int>();

        public GiftBoxService(GameState state, ItemTable table, IItemModifierSource itemModifierSource)
        {
            _state = state;
            _table = table;
            _itemModifierSource = itemModifierSource;
            _claimedAtSessionStart = state.ClaimedGiftCount;

            RefreshWrappedDice();
            _state.OnDiceCountChanged += RefreshByDiceCount;
            _state.OnItemsChanged += RefreshWrappedDice;
        }

        public event Action OnWrappedDiceChanged;

        public event Action<int> OnGiftOpened;

        public IReadOnlyList<int> WrappedDieIndices
        {
            get { return _wrappedDieIndices; }
        }

        // 다음 선물 상자를 받는 보유 주사위 수(진행 표시용).
        public int CalculateNextGiftDiceCount()
        {
            double thresholdMultiplier = _itemModifierSource.CalculateModifiers().GiftThresholdMultiplier;
            return CalculateGiftDiceCount(CountEarnedGifts(thresholdMultiplier) + 1, thresholdMultiplier);
        }

        public bool TryOpenGift(int dieIndex)
        {
            if (!_wrappedDieIndices.Contains(dieIndex))
            {
                return false;
            }

            _openedDieIndices.Add(dieIndex);
            _wrappedDieIndices.Remove(dieIndex);
            OnGiftOpened?.Invoke(dieIndex);
            OnWrappedDiceChanged?.Invoke();
            return true;
        }

        public void Dispose()
        {
            _state.OnDiceCountChanged -= RefreshByDiceCount;
            _state.OnItemsChanged -= RefreshWrappedDice;
        }

        private void RefreshByDiceCount(int totalDiceCount)
        {
            RefreshWrappedDice();
        }

        private void RefreshWrappedDice()
        {
            double thresholdMultiplier = _itemModifierSource.CalculateModifiers().GiftThresholdMultiplier;
            int earnedGifts = CountEarnedGifts(thresholdMultiplier);
            _wrappedDieIndices.Clear();
            for (int giftNumber = _claimedAtSessionStart + 1; giftNumber <= earnedGifts; giftNumber++)
            {
                int dieIndex = CalculateGiftDiceCount(giftNumber, thresholdMultiplier) - 1;
                if (!_openedDieIndices.Contains(dieIndex) && !_wrappedDieIndices.Contains(dieIndex))
                {
                    _wrappedDieIndices.Add(dieIndex);
                }
            }

            OnWrappedDiceChanged?.Invoke();
        }

        private int CountEarnedGifts(double thresholdMultiplier)
        {
            int totalDiceCount = _state.TotalDiceCount;
            int earnedGifts = 0;
            while (CalculateGiftDiceCount(earnedGifts + 1, thresholdMultiplier) <= totalDiceCount)
            {
                earnedGifts++;
            }

            return earnedGifts;
        }

        private int CalculateGiftDiceCount(int giftNumber, double thresholdMultiplier)
        {
            double diceCount = _table.GiftBaseDice * Math.Pow(giftNumber, _table.GiftExponent) * thresholdMultiplier;
            return Math.Max(MinGiftDiceCount, (int)Math.Round(diceCount));
        }
    }
}
