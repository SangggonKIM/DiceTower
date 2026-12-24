using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 주사위 종류마다 유리 전시대 하나. 잘 나오지 않는 종류일수록 왼쪽에 둔다.
    public sealed class DiceShowcaseView : ViewBase
    {
        private const float StandDelaySeconds = 0.35f;

        [Tooltip("왼쪽부터 차례로.")]
        [SerializeField] private DiceStandView[] _stands;
        [SerializeField] private DiceStandLookTable _looks;
        [SerializeField] private DiceArrivalTierTable _arrivalTiers;

        private readonly Dictionary<string, DiceStandView> _standByDiceId = new Dictionary<string, DiceStandView>();
        private readonly Dictionary<string, int> _shownCountByDiceId = new Dictionary<string, int>();
        private GameState _state;
        private DiceKindRoller _diceKindRoller;

        public void Construct(GameState state, DiceKindRoller diceKindRoller)
        {
            _state = state;
            _diceKindRoller = diceKindRoller;
            ExhibitDice();
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnUpgradeLevelChanged += RenderProbabilities;
            _state.OnDiceCountChanged += RenderArrivedDice;
            RenderProbabilities(null, 0);
            foreach (KeyValuePair<string, DiceStandView> stand in _standByDiceId)
            {
                ShowCount(stand.Key, stand.Value);
            }
        }

        protected override void Unsubscribe()
        {
            _state.OnUpgradeLevelChanged -= RenderProbabilities;
            _state.OnDiceCountChanged -= RenderArrivedDice;
        }

        // LUCK 강화로 확률이 바뀌어도 자리가 바뀌지 않게 강화가 없는 가중치로 줄을 세운다.
        private void ExhibitDice()
        {
            List<DiceDropRate> dropRates = _diceKindRoller.CalculateDropRates();
            dropRates.Sort((left, right) => left.Dice.Weight.CompareTo(right.Dice.Weight));
            for (int standOrder = 0; standOrder < _stands.Length; standOrder++)
            {
                bool isUsed = standOrder < dropRates.Count;
                _stands[standOrder].gameObject.SetActive(isUsed);
                if (isUsed)
                {
                    DiceRow dice = dropRates[standOrder].Dice;
                    _standByDiceId[dice.Id] = _stands[standOrder];
                    _stands[standOrder].Exhibit(dice, _looks.FindLook(dice.Rarity), standOrder * StandDelaySeconds);
                }
            }
        }

        private void RenderProbabilities(string upgradeId, int level)
        {
            foreach (DiceDropRate dropRate in _diceKindRoller.CalculateDropRates())
            {
                if (_standByDiceId.TryGetValue(dropRate.Dice.Id, out DiceStandView stand))
                {
                    stand.ShowProbability(dropRate.Probability);
                }
            }
        }

        private void RenderArrivedDice(int totalDiceCount)
        {
            foreach (KeyValuePair<string, DiceStandView> stand in _standByDiceId)
            {
                int count = _state.GetDiceCount(stand.Key);
                int addedCount = count - _shownCountByDiceId[stand.Key];
                if (addedCount > 0)
                {
                    _shownCountByDiceId[stand.Key] = count;
                    stand.Value.PlayArrival(count, _arrivalTiers.FindTier(addedCount).StandPower);
                }
                else if (addedCount < 0)
                {
                    ShowCount(stand.Key, stand.Value);
                }
            }
        }

        private void ShowCount(string diceId, DiceStandView stand)
        {
            int count = _state.GetDiceCount(diceId);
            _shownCountByDiceId[diceId] = count;
            stand.ShowCount(count);
        }
    }
}
