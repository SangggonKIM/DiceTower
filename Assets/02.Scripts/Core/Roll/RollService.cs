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
        private readonly DiceEffectRegistry _diceEffectRegistry;
        private readonly DiceGrantPlanner _diceGrantPlanner;
        private readonly IItemModifierSource _itemModifierSource;
        private readonly ItemRollPlanner _itemRollPlanner;
        private readonly Dictionary<string, DiceRow> _diceById = new Dictionary<string, DiceRow>();
        private readonly double _clearGold;

        private List<RolledDie> _pendingRolledDice;
        private RollShake _pendingShake;
        private ItemModifiers _pendingItems;
        private ItemRollBonus _pendingItemBonus;

        public RollService(
            GameState state,
            DiceTable diceTable,
            BalanceTable balance,
            DiceFaceRoller faceRoller,
            RollScoreCalculator scoreCalculator,
            IAugmentModifierSource augmentModifierSource,
            DiceEffectRegistry diceEffectRegistry,
            DiceGrantPlanner diceGrantPlanner,
            IItemModifierSource itemModifierSource,
            ItemRollPlanner itemRollPlanner)
        {
            _itemModifierSource = itemModifierSource;
            _itemRollPlanner = itemRollPlanner;
            _state = state;
            _faceRoller = faceRoller;
            _scoreCalculator = scoreCalculator;
            _augmentModifierSource = augmentModifierSource;
            _diceEffectRegistry = diceEffectRegistry;
            _diceGrantPlanner = diceGrantPlanner;
            _clearGold = balance.ClearGold;
            foreach (DiceRow dice in diceTable.Dice)
            {
                _diceById[dice.Id] = dice;
            }
        }

        public event Action<RollResult> OnRollCompleted;

        // 토스할 때 아이템이 정한 값(룰렛 눈 등). 연출이 이번 굴림의 아이템 발동을 미리 보여 줄 때 쓴다.
        public event Action<ItemRollBonus> OnRollItemsPlanned;

        // 한 번의 굴림으로 처음 ClearGold 이상을 벌었을 때 한 번만 낸다(기획서 14절, 엔딩은 1회).
        public event Action<ClearSummary> OnGameCleared;

        public bool IsRollInProgress
        {
            get { return _pendingRolledDice != null; }
        }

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

        // lineup은 통 안 주사위 순서. 돌려주는 눈 목록도 같은 순서다.
        public IReadOnlyList<RolledDie> BeginRoll(RollShake shake, IReadOnlyList<DiceRow> lineup, bool isAutoRoll)
        {
            if (IsRollInProgress)
            {
                throw new InvalidOperationException("이전 굴림이 끝나기 전에 새 굴림을 시작했다.");
            }

            double luckySixBonusPoints = _augmentModifierSource.CalculateModifiers().LuckySixBonusPoints;
            _pendingShake = shake;
            _pendingItems = _itemModifierSource.CalculateModifiers();
            _pendingItemBonus = _itemRollPlanner.PlanRollAtToss(_pendingItems, _state.RollCount + 1, isAutoRoll);
            _pendingRolledDice = new List<RolledDie>(lineup.Count);
            foreach (DiceRow dice in lineup)
            {
                _pendingRolledDice.Add(RollDie(dice, luckySixBonusPoints));
            }

            _itemRollPlanner.ApplyToRolledDice(_pendingRolledDice, _pendingItems);
            OnRollItemsPlanned?.Invoke(_pendingItemBonus);
            return _pendingRolledDice;
        }

        public int CountSettleTargets(int dieIndex)
        {
            DiceRow dice = _pendingRolledDice[dieIndex].Dice;
            return _diceEffectRegistry.FindEffect(dice).CountSettleTargets(dice);
        }

        // 정착한 주사위의 효과(예: Explosive)를 적용하고, 눈이 실제로 오른 주사위 목록을 돌려준다.
        public IReadOnlyList<DieFaceRaise> SettleDie(int dieIndex, IReadOnlyList<int> nearbyDieIndices)
        {
            if (!IsRollInProgress)
            {
                throw new InvalidOperationException("굴림이 끝난 뒤에 주사위를 정착시키려고 했다.");
            }

            var context = new DiceSettleContext(dieIndex, nearbyDieIndices, _pendingRolledDice);
            _diceEffectRegistry.FindEffect(context.SourceDie.Dice).ApplyOnSettle(context);
            return context.Raises;
        }

        public RollResult CompleteRoll()
        {
            if (!IsRollInProgress)
            {
                throw new InvalidOperationException("시작하지 않은 굴림을 끝내려고 했다.");
            }

            List<RolledDie> rolledDice = _pendingRolledDice;
            _pendingRolledDice = null;

            DiceGrant diceGrant = PlanDiceGrant(rolledDice);
            _itemRollPlanner.PlanRollAtCompletion(_pendingItemBonus, _pendingItems);
            RollResult result = _scoreCalculator.CalculateRollResult(rolledDice, rolledDice.Count, _pendingShake, diceGrant, _pendingItems, _pendingItemBonus);
            bool isClearReached = result.Gold >= _clearGold;
            bool isFirstClear = isClearReached && !_state.IsCleared;
            _state.ApplyRollGold(result.Gold, isClearReached);
            if (!diceGrant.IsEmpty)
            {
                _state.ApplyDiceGrant(diceGrant);
            }

            OnRollCompleted?.Invoke(result);
            if (isFirstClear)
            {
                OnGameCleared?.Invoke(ClearSummary.FromState(_state));
            }

            return result;
        }

        private DiceGrant PlanDiceGrant(List<RolledDie> rolledDice)
        {
            var tally = new DiceRewardTally();
            foreach (RolledDie rolledDie in rolledDice)
            {
                _diceEffectRegistry.FindEffect(rolledDie.Dice).ApplyOnRollComplete(rolledDie, tally);
            }

            return _diceGrantPlanner.PlanGenesisGrant(tally.GenesisGainCount, _state.DiceCountsById);
        }

        // 기획서 11절 LUCKY SIX: 실제 눈 6이면 적립하고 그 주사위만 1회 다시 굴린다. 다시 나온 6은 적립하지 않는다.
        // HORSESHOE는 처음 나온 눈과 다시 굴린 눈 모두에 적용한다(뒤집혀 나온 6도 LUCKY SIX 대상).
        private RolledDie RollDie(DiceRow dice, double luckySixBonusPoints)
        {
            RolledDie rolledDie = _itemRollPlanner.FlipFace(new RolledDie(dice, _faceRoller.RollFace(dice)), _pendingItems);
            if (luckySixBonusPoints <= 0 || rolledDie.Face != DiceFaceCounts.MaxFace)
            {
                return rolledDie;
            }

            RolledDie rerolled = rolledDie.RerollWithBonus(_faceRoller.RollFace(dice), luckySixBonusPoints);
            return _itemRollPlanner.FlipFace(rerolled, _pendingItems);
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
