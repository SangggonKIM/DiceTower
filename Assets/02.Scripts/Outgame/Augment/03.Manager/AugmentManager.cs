using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Outgame.Augment
{
    // 기획서 11절: 누적 획득 골드가 넘은 기준 수 - 보유 증강 수 = 남은 선택 횟수. 저장 필드 없이 매번 계산한다.
    // 선택지는 저장하지 않아서 다시 접속하면 새로 뽑는다.
    public sealed class AugmentManager : IDisposable
    {
        private const double MinLogGold = 1;
        private const double FullProgress = 1;

        private readonly GameState _state;
        private readonly AugmentTable _table;
        private readonly IRandomSource _randomSource;
        private readonly IItemModifierSource _itemModifierSource;

        private AugmentOffer _currentOffer;

        public AugmentManager(GameState state, AugmentTable table, IRandomSource randomSource, IItemModifierSource itemModifierSource)
        {
            _itemModifierSource = itemModifierSource;
            _state = state;
            _table = table;
            _randomSource = randomSource;

            _state.OnGoldChanged += RefreshByGold;
            _state.OnAugmentAdded += RefreshByAugment;
            _state.OnItemsChanged += RefreshByItems;
            RefreshOffer();
        }

        public event Action OnOfferChanged;

        public event Action OnProgressChanged;

        public AugmentOffer CurrentOffer
        {
            get { return _currentOffer; }
        }

        public int ChoiceCount
        {
            get { return _table.ChoiceCount; }
        }

        public bool HasOffer
        {
            get { return _currentOffer != null; }
        }

        public AugmentProgress CalculateProgress()
        {
            int reachedCount = CountReachedThresholds(_state.TotalEarnedGold);
            int ownedCount = _state.AugmentIds.Count;
            double nextThreshold = CalculateThreshold(reachedCount);
            double ratio = CalculateProgressRatio(reachedCount, nextThreshold);
            return new AugmentProgress(ownedCount, Math.Max(0, reachedCount - ownedCount), _state.TotalEarnedGold, nextThreshold, ratio);
        }

        public AugmentRow FindAugment(string augmentId)
        {
            foreach (AugmentRow augment in _table.Augments)
            {
                if (augment.Id == augmentId)
                {
                    return augment;
                }
            }

            throw new ArgumentException($"AugmentTable에 없는 증강: {augmentId}");
        }

        public int CountStacks(string augmentId)
        {
            int stackCount = 0;
            foreach (string ownedId in _state.AugmentIds)
            {
                stackCount += ownedId == augmentId ? 1 : 0;
            }

            return stackCount;
        }

        // 같은 증강을 여러 번 고르면 효과가 곱으로 쌓인다(Value^개수).
        public double CalculateStackedValue(AugmentRow augment)
        {
            return augment.Stackable ? Math.Pow(augment.Value, CountStacks(augment.Id)) : augment.Value;
        }

        public void PickAugment(int choiceIndex)
        {
            if (_currentOffer == null || choiceIndex < 0 || choiceIndex >= _currentOffer.Choices.Count)
            {
                throw new InvalidOperationException($"고를 수 없는 증강 선택지: {choiceIndex}");
            }

            AugmentRow picked = _currentOffer.Choices[choiceIndex];
            _currentOffer = null;
            _state.AddAugment(picked.Id);
            if (_currentOffer == null)
            {
                OnOfferChanged?.Invoke();
            }
        }

        public void Dispose()
        {
            _state.OnGoldChanged -= RefreshByGold;
            _state.OnAugmentAdded -= RefreshByAugment;
            _state.OnItemsChanged -= RefreshByItems;
        }

        // k번째(0부터) 기준 = FirstThreshold × ThresholdGrowth^k. GOLDEN TICKET이 있으면 증가율을 아이템 값으로 바꾼다.
        private double CalculateThreshold(int thresholdIndex)
        {
            double itemGrowth = _itemModifierSource.CalculateModifiers().AugmentThresholdGrowth;
            double growth = itemGrowth > 0 ? itemGrowth : _table.ThresholdGrowth;
            return _table.FirstThreshold * Math.Pow(growth, thresholdIndex);
        }

        private int CountReachedThresholds(double earnedGold)
        {
            int reachedCount = 0;
            while (earnedGold >= CalculateThreshold(reachedCount))
            {
                reachedCount++;
            }

            return reachedCount;
        }

        private double CalculateProgressRatio(int reachedCount, double nextThreshold)
        {
            double previousThreshold = reachedCount == 0 ? MinLogGold : CalculateThreshold(reachedCount - 1);
            double earnedGold = Math.Max(_state.TotalEarnedGold, MinLogGold);
            double ratio = Math.Log(earnedGold / previousThreshold) / Math.Log(nextThreshold / previousThreshold);
            return Math.Max(0, Math.Min(FullProgress, ratio));
        }

        private void RefreshByGold(double gold)
        {
            RefreshOffer();
            OnProgressChanged?.Invoke();
        }

        private void RefreshByAugment(string augmentId)
        {
            RefreshOffer();
            OnProgressChanged?.Invoke();
        }

        private void RefreshByItems()
        {
            RefreshOffer();
            OnProgressChanged?.Invoke();
        }

        private void RefreshOffer()
        {
            if (_currentOffer != null || CalculateProgress().PendingPickCount == 0)
            {
                return;
            }

            List<AugmentRow> candidates = ListPickableAugments();
            if (candidates.Count == 0)
            {
                return;
            }

            _currentOffer = new AugmentOffer(DrawDistinctChoices(candidates));
            OnOfferChanged?.Invoke();
        }

        private List<AugmentRow> ListPickableAugments()
        {
            var candidates = new List<AugmentRow>(_table.Augments.Length);
            foreach (AugmentRow augment in _table.Augments)
            {
                if (augment.Stackable || CountStacks(augment.Id) == 0)
                {
                    candidates.Add(augment);
                }
            }

            return candidates;
        }

        // 앞에서부터 ChoiceCount개만 섞는 부분 Fisher-Yates.
        private List<AugmentRow> DrawDistinctChoices(List<AugmentRow> candidates)
        {
            int choiceCount = Math.Min(_table.ChoiceCount, candidates.Count);
            for (int slot = 0; slot < choiceCount; slot++)
            {
                int swapIndex = slot + (int)(_randomSource.NextDouble() * (candidates.Count - slot));
                (candidates[slot], candidates[swapIndex]) = (candidates[swapIndex], candidates[slot]);
            }

            return candidates.GetRange(0, choiceCount);
        }
    }
}
