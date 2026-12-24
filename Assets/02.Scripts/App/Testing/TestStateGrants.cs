using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Data;

namespace Game.App
{
    public static class TestStateGrants
    {
        private const double MinGrantedGold = 1000;

        public static void MultiplyGold(GameState state, double multiplier)
        {
            state.GrantGold(Math.Max(MinGrantedGold, state.Gold * (multiplier - 1)));
        }

        public static void AddStartDice(GameState state, BalanceTable balance, int diceCount)
        {
            int addedCount = Math.Min(diceCount, balance.MaxDiceCount - state.TotalDiceCount);
            if (addedCount > 0)
            {
                state.ApplyDiceGrant(new DiceGrant(Enumerable.Repeat(balance.StartDiceId, addedCount).ToList(), new List<DicePromotion>()));
            }
        }
    }
}
