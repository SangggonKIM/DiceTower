using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 기획서 7절 Genesis: 공짜 주사위 종류는 구매와 같은 확률표(LUCK 적용)로 정한다.
    // 통이 꽉 차면 남은 개수만큼 낮은 등급부터 한 단계씩 승급한다(Normal이 없으면 그다음 등급). Legendary로는 승급하지 않는다.
    public sealed class DiceGrantPlanner
    {
        private const int Unlimited = 0;

        private readonly DiceRankLadder _rankLadder;
        private readonly DiceKindRoller _diceKindRoller;
        private readonly int _maxDiceCount;
        private readonly int _maxGainPerRoll;

        public DiceGrantPlanner(DiceTable diceTable, BalanceTable balance, DiceKindRoller diceKindRoller)
        {
            _rankLadder = new DiceRankLadder(diceTable, dice => dice.Rarity != Rarities.Legendary);
            _diceKindRoller = diceKindRoller;
            _maxDiceCount = balance.MaxDiceCount;
            _maxGainPerRoll = balance.Genesis.MaxGainPerRoll;
        }

        public DiceGrant PlanGenesisGrant(int genesisGainCount, IReadOnlyDictionary<string, int> diceCountsById)
        {
            int gainCount = _maxGainPerRoll == Unlimited ? genesisGainCount : Math.Min(genesisGainCount, _maxGainPerRoll);
            if (gainCount <= 0)
            {
                return DiceGrant.Empty;
            }

            var countsById = new Dictionary<string, int>();
            int totalCount = 0;
            foreach (KeyValuePair<string, int> owned in diceCountsById)
            {
                countsById[owned.Key] = owned.Value;
                totalCount += owned.Value;
            }

            int addCount = Math.Min(gainCount, Math.Max(0, _maxDiceCount - totalCount));
            List<string> addedDiceIds = addCount > 0 ? _diceKindRoller.RollDiceIds(addCount) : new List<string>();
            foreach (string diceId in addedDiceIds)
            {
                countsById.TryGetValue(diceId, out int count);
                countsById[diceId] = count + 1;
            }

            return new DiceGrant(addedDiceIds, _rankLadder.PlanPromotionsInPlace(gainCount - addCount, countsById));
        }
    }
}
