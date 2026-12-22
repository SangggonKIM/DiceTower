using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    public sealed class RollService
    {
        private readonly GameState _state;
        private readonly DiceFaceRoller _faceRoller;
        private readonly RollScoreCalculator _scoreCalculator;
        private readonly Dictionary<string, DiceRow> _diceById = new Dictionary<string, DiceRow>();
        private readonly double _clearGold;

        public RollService(
            GameState state,
            DiceTable diceTable,
            BalanceTable balance,
            DiceFaceRoller faceRoller,
            RollScoreCalculator scoreCalculator)
        {
            _state = state;
            _faceRoller = faceRoller;
            _scoreCalculator = scoreCalculator;
            _clearGold = balance.ClearGold;
            foreach (DiceRow dice in diceTable.Dice)
            {
                _diceById[dice.Id] = dice;
            }
        }

        public event Action<RollResult> OnRollCompleted;

        public RollResult RollAllDice()
        {
            List<RolledDie> rolledDice = RollOwnedDice();
            RollResult result = _scoreCalculator.CalculateRollResult(rolledDice, _state.TotalDiceCount);
            _state.ApplyRollGold(result.Gold, isClearReached: result.Gold >= _clearGold);
            OnRollCompleted?.Invoke(result);
            return result;
        }

        private List<RolledDie> RollOwnedDice()
        {
            var rolledDice = new List<RolledDie>(_state.TotalDiceCount);
            foreach (KeyValuePair<string, int> owned in _state.DiceCountsById)
            {
                if (!_diceById.TryGetValue(owned.Key, out DiceRow dice))
                {
                    throw new InvalidOperationException($"DiceTable에 없는 보유 주사위: {owned.Key}");
                }

                for (int copy = 0; copy < owned.Value; copy++)
                {
                    rolledDice.Add(new RolledDie(dice, _faceRoller.RollFace(dice)));
                }
            }

            return rolledDice;
        }
    }
}
