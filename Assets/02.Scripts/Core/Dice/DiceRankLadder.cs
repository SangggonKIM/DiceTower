using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 승급 사다리: DiceTable 행 순서를 낮은 등급 → 높은 등급으로 보고, 가장 낮은 승급 가능 주사위부터 RankUpTo로 한 단계씩 올린다.
    // 어디까지 올릴 수 있는지는 쓰는 쪽이 정한다(Genesis: Legendary 금지, 승급 상점: BalanceTable RankUp.TopDiceId까지).
    public sealed class DiceRankLadder
    {
        private readonly DiceRow[] _diceByRankOrder;
        private readonly Dictionary<string, DiceRow> _diceById = new Dictionary<string, DiceRow>();
        private readonly Func<DiceRow, bool> _canPromoteInto;

        public DiceRankLadder(DiceTable diceTable, Func<DiceRow, bool> canPromoteInto)
        {
            _diceByRankOrder = diceTable.Dice;
            foreach (DiceRow dice in diceTable.Dice)
            {
                _diceById[dice.Id] = dice;
            }

            _canPromoteInto = canPromoteInto;
        }

        public List<DicePromotion> PlanPromotions(int promotionCount, IReadOnlyDictionary<string, int> diceCountsById)
        {
            var countsById = new Dictionary<string, int>();
            foreach (KeyValuePair<string, int> owned in diceCountsById)
            {
                countsById[owned.Key] = owned.Value;
            }

            return PlanPromotionsInPlace(promotionCount, countsById);
        }

        // countsById를 승급 결과로 바꾼다.
        public List<DicePromotion> PlanPromotionsInPlace(int promotionCount, Dictionary<string, int> countsById)
        {
            var promotions = new List<DicePromotion>();
            for (int order = 0; order < promotionCount; order++)
            {
                DiceRow from = FindLowestPromotableDice(countsById);
                if (from == null)
                {
                    break;
                }

                countsById[from.Id]--;
                countsById.TryGetValue(from.RankUpTo, out int toCount);
                countsById[from.RankUpTo] = toCount + 1;
                promotions.Add(new DicePromotion(from.Id, from.RankUpTo));
            }

            return promotions;
        }

        // 지금 보유 주사위를 끝까지 올리려면 남은 승급 단계 수.
        public int CountRemainingPromotions(IReadOnlyDictionary<string, int> diceCountsById)
        {
            int remaining = 0;
            foreach (KeyValuePair<string, int> owned in diceCountsById)
            {
                if (_diceById.TryGetValue(owned.Key, out DiceRow dice))
                {
                    remaining += owned.Value * CountStepsToTop(dice);
                }
            }

            return remaining;
        }

        public int CountStepsToTop(string diceId)
        {
            return CountStepsToTop(_diceById[diceId]);
        }

        private bool CanPromote(DiceRow dice)
        {
            return !string.IsNullOrEmpty(dice.RankUpTo) && _canPromoteInto(_diceById[dice.RankUpTo]);
        }

        private int CountStepsToTop(DiceRow dice)
        {
            int steps = 0;
            DiceRow current = dice;
            while (CanPromote(current))
            {
                current = _diceById[current.RankUpTo];
                steps++;
            }

            return steps;
        }

        private DiceRow FindLowestPromotableDice(Dictionary<string, int> countsById)
        {
            foreach (DiceRow dice in _diceByRankOrder)
            {
                bool isOwned = countsById.TryGetValue(dice.Id, out int count) && count > 0;
                if (isOwned && CanPromote(dice))
                {
                    return dice;
                }
            }

            return null;
        }
    }
}
