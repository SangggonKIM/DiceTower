using System;
using System.Collections.Generic;
using DG.Tweening;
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
        [SerializeField] private DiceTooltipView _tooltip;

        [Header("유리가 울리는 소리")]
        [SerializeField] private SfxData _arrivalSfx;
        [Tooltip("희귀하고 많이 들어올수록 크고 높게 울린다.")]
        [SerializeField] private SfxIntensityData _arrivalIntensity;
        [Tooltip("여러 종류가 함께 들어오면 흔한 것부터 이 간격으로 차례로 울린다.")]
        [SerializeField, Min(0f)] private float _arrivalGapSeconds = 0.07f;

        private readonly Dictionary<string, DiceStandView> _standByDiceId = new Dictionary<string, DiceStandView>();
        private readonly Dictionary<string, int> _shownCountByDiceId = new Dictionary<string, int>();
        private GameState _state;
        private readonly List<float> _arrivalStrengths = new List<float>();
        private DiceKindRoller _diceKindRoller;
        private ISfxPlayer _sfxPlayer;
        private Sequence _ringing;

        public void Construct(GameState state, DiceKindRoller diceKindRoller, ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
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
                stand.Value.OnHoverChanged += ShowTooltip;
                ShowCount(stand.Key, stand.Value);
            }

            _tooltip.Hide();
        }

        protected override void Unsubscribe()
        {
            _state.OnUpgradeLevelChanged -= RenderProbabilities;
            _state.OnDiceCountChanged -= RenderArrivedDice;
            _ringing?.Kill();
            foreach (DiceStandView stand in _standByDiceId.Values)
            {
                stand.OnHoverChanged -= ShowTooltip;
            }

            _tooltip.Hide();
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
            _arrivalStrengths.Clear();
            foreach (KeyValuePair<string, DiceStandView> stand in _standByDiceId)
            {
                int count = _state.GetDiceCount(stand.Key);
                int addedCount = count - _shownCountByDiceId[stand.Key];
                if (addedCount > 0)
                {
                    _shownCountByDiceId[stand.Key] = count;
                    float strength = stand.Value.ArrivalStrengthAt(_arrivalTiers.FindTier(addedCount).StandPower);
                    stand.Value.PlayArrival(count, strength);
                    _arrivalStrengths.Add(strength);
                }
                else if (addedCount < 0)
                {
                    ShowCount(stand.Key, stand.Value);
                }
            }

            RingArrivals();
        }

        // 전시대는 희귀한 것부터 늘어서 있어서, 거꾸로 울려야 음이 점점 올라간다.
        private void RingArrivals()
        {
            _ringing?.Kill();
            _ringing = DOTween.Sequence().SetUpdate(true);
            for (int order = 0; order < _arrivalStrengths.Count; order++)
            {
                SfxShape shape = _arrivalIntensity.ShapeAtIntensity(_arrivalStrengths[_arrivalStrengths.Count - 1 - order]);
                _ringing.InsertCallback(order * _arrivalGapSeconds, () => _sfxPlayer.PlaySfx(_arrivalSfx, shape));
            }
        }

        private void ShowTooltip(DiceStandView stand, bool isHovered)
        {
            if (isHovered)
            {
                _tooltip.Show(stand.Dice, stand.DiceColor, (RectTransform)stand.transform);
            }
            else
            {
                _tooltip.Hide();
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
