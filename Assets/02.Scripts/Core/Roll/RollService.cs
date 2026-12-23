using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 눈은 토스할 때 정하고(BeginRoll), 점수는 주사위가 전부 정착한 뒤 반영한다(CompleteRoll).
    public sealed class RollService
    {
        private readonly GameState _state;
        private readonly DiceFaceRoller _faceRoller;
        private readonly RollScoreCalculator _scoreCalculator;
        private readonly IAugmentModifierSource _augmentModifierSource;
        private readonly Dictionary<string, DiceRow> _diceById = new Dictionary<string, DiceRow>();
        private readonly double _clearGold;

        private List<RolledDie> _pendingRolledDice;
        private RollShake _pendingShake;

        public RollService(
            GameState state,
            DiceTable diceTable,
            BalanceTable balance,
            DiceFaceRoller faceRoller,
            RollScoreCalculator scoreCalculator,
            IAugmentModifierSource augmentModifierSource)
        {
            _state = state;
            _faceRoller = faceRoller;
            _scoreCalculator = scoreCalculator;
            _augmentModifierSource = augmentModifierSource;
            _clearGold = balance.ClearGold;
            foreach (DiceRow dice in diceTable.Dice)
            {
                _diceById[dice.Id] = dice;
            }
        }

        public event Action<RollResult> OnRollCompleted;

        public bool IsRollInProgress
        {
            get { return _pendingRolledDice != null; }
        }

        // BeginRoll이 돌려주는 눈 목록과 같은 순서다.
        public List<DiceRow> ListOwnedDice()
        {
            var ownedDice = new List<DiceRow>(_state.TotalDiceCount);
            foreach (KeyValuePair<string, int> owned in _state.DiceCountsById)
            {
                DiceRow dice = FindDice(owned.Key);
                for (int copy = 0; copy < owned.Value; copy++)
                {
                    ownedDice.Add(dice);
                }
            }

            return ownedDice;
        }

        public IReadOnlyList<RolledDie> BeginRoll(RollShake shake)
        {
            if (IsRollInProgress)
            {
                throw new InvalidOperationException("이전 굴림이 끝나기 전에 새 굴림을 시작했다.");
            }

            List<DiceRow> ownedDice = ListOwnedDice();
            double luckySixBonusPoints = _augmentModifierSource.CalculateModifiers().LuckySixBonusPoints;
            _pendingShake = shake;
            _pendingRolledDice = new List<RolledDie>(ownedDice.Count);
            foreach (DiceRow dice in ownedDice)
            {
                _pendingRolledDice.Add(RollDie(dice, luckySixBonusPoints));
            }

            return _pendingRolledDice;
        }

        public void MarkPerfectDie(int dieIndex)
        {
            if (!IsRollInProgress)
            {
                throw new InvalidOperationException("굴림이 끝난 뒤에 PERFECT를 표시하려고 했다.");
            }

            _pendingRolledDice[dieIndex] = _pendingRolledDice[dieIndex].MarkPerfect();
        }

        public RollResult CompleteRoll()
        {
            if (!IsRollInProgress)
            {
                throw new InvalidOperationException("시작하지 않은 굴림을 끝내려고 했다.");
            }

            List<RolledDie> rolledDice = _pendingRolledDice;
            _pendingRolledDice = null;

            RollResult result = _scoreCalculator.CalculateRollResult(rolledDice, rolledDice.Count, _pendingShake);
            _state.ApplyRollGold(result.Gold, isClearReached: result.Gold >= _clearGold);
            OnRollCompleted?.Invoke(result);
            return result;
        }

        // 기획서 11절 LUCKY SIX: 실제 눈 6이면 적립하고 그 주사위만 1회 다시 굴린다. 다시 나온 6은 적립하지 않는다.
        private RolledDie RollDie(DiceRow dice, double luckySixBonusPoints)
        {
            var rolledDie = new RolledDie(dice, _faceRoller.RollFace(dice));
            if (luckySixBonusPoints <= 0 || rolledDie.Face != DiceFaceCounts.MaxFace)
            {
                return rolledDie;
            }

            return rolledDie.RerollWithBonus(_faceRoller.RollFace(dice), luckySixBonusPoints);
        }

        private DiceRow FindDice(string diceId)
        {
            if (!_diceById.TryGetValue(diceId, out DiceRow dice))
            {
                throw new InvalidOperationException($"DiceTable에 없는 보유 주사위: {diceId}");
            }

            return dice;
        }
    }
}
