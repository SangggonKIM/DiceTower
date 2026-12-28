using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 주사위 패널 아래 컨베이어 벨트. 왼쪽에는 지금 마일스톤(열린 상자와 배수 코인), 오른쪽에는 다음 마일스톤의 닫힌 상자가 있다.
    public sealed class MilestoneBeltView : ViewBase
    {
        // 상자가 움츠렸다가 뚜껑이 들리기까지의 시간. 빛과 조각은 뚜껑이 들리는 순간에 터진다.
        private const float OpenLeadSeconds = 0.14f;
        private const float CoinDelaySeconds = 0.1f;

        [SerializeField] private BeltTreadView _belt;
        [Tooltip("하나는 열려 있고 하나는 기다린다. 마일스톤마다 역할을 바꿔 쓴다.")]
        [SerializeField] private MilestoneChestView[] _chests;
        [SerializeField] private MilestoneCoinView _coin;
        [SerializeField] private EnergyFlightView _energy;
        [Tooltip("점수판 가운데 숫자. 빛이 여기서 출발한다.")]
        [SerializeField] private Transform _countdownSource;
        [SerializeField] private OneShotFlipbookView _chestSmoke;
        [SerializeField] private OneShotFlipbookView _coinSmoke;
        [SerializeField] private PieceBurstView _openPieces;
        [SerializeField] private Image _openFlash;

        [Header("자리(벨트 왼쪽 끝에서 가운데까지, 기준 해상도 px)")]
        [SerializeField] private float _openChestX = 52f;
        [SerializeField] private float _waitingChestX = 312f;
        [SerializeField] private Vector2 _coinPosition = new Vector2(140f, 0f);
        [SerializeField] private Vector2 _coinExitOffset = new Vector2(0f, 34f);

        [Header("시간")]
        [SerializeField, Min(0.05f)] private float _flightSeconds = 0.42f;
        [SerializeField, Min(0.05f)] private float _chargeSeconds = 0.38f;
        [SerializeField, Min(0.05f)] private float _rideSeconds = 0.75f;
        [SerializeField, Min(0.05f)] private float _coinDropSeconds = 0.5f;
        [SerializeField, Min(0f)] private float _openPieceDistance = 110f;
        [SerializeField, Min(0f)] private float _openScreenShake = 0.05f;

        private IMilestoneCountdown _countdown;
        private GameState _state;
        private MilestoneSettings _milestone;
        private IItemModifierSource _itemModifierSource;
        private IGameFeel _gameFeel;
        private int _maxDiceCount;
        private int _waitingChestIndex;
        private int _reachedDiceCount;
        private int _shownDiceCount;
        private float _beltTravel;
        private Sequence _delivering;

        public event Action OnRewardVanished;

        public event Action OnEnergyLaunched;

        public event Action OnChestCharged;

        public event Action OnBeltStarted;

        // 뚜껑이 들리기 직전, 상자가 움츠리기 시작할 때.
        public event Action OnChestUnlatched;

        public event Action OnChestOpened;

        public event Action OnCoinLanded;

        public float RideSeconds
        {
            get { return _rideSeconds; }
        }

        private MilestoneChestView WaitingChest
        {
            get { return _chests[_waitingChestIndex]; }
        }

        private MilestoneChestView OtherChest
        {
            get { return _chests[(_waitingChestIndex + 1) % _chests.Length]; }
        }

        public void Construct(
            IMilestoneCountdown countdown,
            GameState state,
            MilestoneSettings milestone,
            int maxDiceCount,
            IItemModifierSource itemModifierSource,
            IGameFeel gameFeel)
        {
            _countdown = countdown;
            _state = state;
            _milestone = milestone;
            _maxDiceCount = maxDiceCount;
            _itemModifierSource = itemModifierSource;
            _gameFeel = gameFeel;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _countdown.OnCountedDown += DeliverReachedMilestone;
            _state.OnItemsChanged += RefreshCoin;
            _reachedDiceCount = _state.TotalDiceCount;
            ShowReached(_reachedDiceCount);
        }

        protected override void Unsubscribe()
        {
            _countdown.OnCountedDown -= DeliverReachedMilestone;
            _state.OnItemsChanged -= RefreshCoin;
            _delivering?.Kill();
        }

        // 배달하는 도중에 다음 마일스톤에 또 닿으면, 끝난 뒤 마지막 것만 한 번 더 배달한다.
        private void DeliverReachedMilestone(int totalDiceCount)
        {
            _reachedDiceCount = totalDiceCount;
            if (!_delivering.IsActive())
            {
                StartDelivery();
            }
        }

        private void StartDelivery()
        {
            bool hasOpenReward = _shownDiceCount >= _milestone.Interval;
            _shownDiceCount = _reachedDiceCount;
            _delivering = DOTween.Sequence().SetUpdate(true).OnComplete(FinishDelivery);
            if (hasOpenReward)
            {
                AppendVanish();
            }

            AppendCharge();
            float arriveTime = AppendRide();
            InsertOpen(arriveTime - OpenLeadSeconds, CalculateShownMultiplier());
        }

        private void AppendVanish()
        {
            _delivering
                .AppendCallback(HideReward)
                .Append(_chestSmoke.CreateBurstTween())
                .Join(_coinSmoke.CreateBurstTween());
        }

        private void HideReward()
        {
            OtherChest.Hide();
            _coin.Hide();
            OnRewardVanished?.Invoke();
        }

        // 연기가 걷히기를 기다리지 않고 빛이 바로 출발한다.
        private void AppendCharge()
        {
            Transform chestCenter = WaitingChest.ChargeTarget;
            _delivering.InsertCallback(0f, () => OnEnergyLaunched?.Invoke());
            _delivering.Insert(0f, _energy.CreateFlight(_countdownSource, chestCenter, _flightSeconds));
            _delivering.InsertCallback(_flightSeconds, () => OnChestCharged?.Invoke());
            _delivering.Insert(_flightSeconds, WaitingChest.CreateCharge(_chargeSeconds));
        }

        // 상자가 왼쪽 자리에 멈추는 시각을 돌려준다.
        private float AppendRide()
        {
            float rideDistance = _waitingChestX - _openChestX;
            float startTravel = _beltTravel;
            MilestoneChestView arrivingChest = OtherChest;
            _delivering.AppendCallback(() =>
            {
                if (HasNextMilestone(_shownDiceCount))
                {
                    arrivingChest.ShowClosed(_waitingChestX + rideDistance);
                }

                OnBeltStarted?.Invoke();
            });
            float departTime = _delivering.Duration();
            _delivering.Insert(departTime, WaitingChest.CreateRide(_openChestX, _rideSeconds));
            _delivering.Insert(departTime, arrivingChest.CreateRide(_waitingChestX, _rideSeconds));
            _delivering.Insert(departTime, ValueTween.Create(0f, rideDistance, _rideSeconds, travelled => RunBelt(startTravel + travelled)).SetEase(Ease.InOutCubic));
            return departTime + _rideSeconds;
        }

        private void InsertOpen(float openTime, double multiplier)
        {
            _delivering.InsertCallback(openTime, () => OnChestUnlatched?.Invoke());
            _delivering.Insert(openTime, WaitingChest.CreateOpen());
            _delivering.InsertCallback(openTime + OpenLeadSeconds, BurstOpen);
            _delivering.Insert(openTime + OpenLeadSeconds, ValueTween.Create(0.9f, 0f, 0.45f, ShowOpenFlash).SetEase(Ease.OutQuad));
            var exitPosition = new Vector2(_openChestX + _coinExitOffset.x, _coinPosition.y + _coinExitOffset.y);
            float dropTime = openTime + OpenLeadSeconds + CoinDelaySeconds;
            _delivering.Insert(dropTime, _coin.CreateDrop(multiplier, exitPosition, _coinPosition, _coinDropSeconds));
            _delivering.InsertCallback(dropTime + _coinDropSeconds, () => OnCoinLanded?.Invoke());
        }

        private void BurstOpen()
        {
            _openPieces.Burst(_openPieces.PieceCapacity, _openPieceDistance);
            _gameFeel.AddScreenShake(_openScreenShake);
            OnChestOpened?.Invoke();
        }

        private void FinishDelivery()
        {
            // 배달하는 동안 아이템이 바뀌었으면 코인에는 출발할 때의 배수가 적혀 있다.
            RefreshCoin();
            MilestoneChestView nextChest = OtherChest;
            _waitingChestIndex = (_waitingChestIndex + 1) % _chests.Length;
            if (HasNextMilestone(_shownDiceCount))
            {
                nextChest.ShowClosed(_waitingChestX);
            }

            if (_reachedDiceCount / _milestone.Interval > _shownDiceCount / _milestone.Interval)
            {
                StartDelivery();
            }
        }

        private void ShowReached(int totalDiceCount)
        {
            _shownDiceCount = totalDiceCount;
            _energy.Hide();
            _chestSmoke.Hide();
            _coinSmoke.Hide();
            ShowOpenFlash(0f);
            RunBelt(_beltTravel);
            if (totalDiceCount >= _milestone.Interval)
            {
                OtherChest.ShowOpen(_openChestX);
                _coin.Show(CalculateShownMultiplier(), _coinPosition);
            }
            else
            {
                OtherChest.Hide();
                _coin.Hide();
            }

            if (HasNextMilestone(totalDiceCount))
            {
                WaitingChest.ShowClosed(_waitingChestX);
            }
            else
            {
                WaitingChest.Hide();
            }
        }

        private void RefreshCoin()
        {
            _coin.ChangeMultiplier(CalculateShownMultiplier());
        }

        private double CalculateShownMultiplier()
        {
            return EconomyCalculator.CalculateMilestoneMultiplier(_shownDiceCount, _milestone, _itemModifierSource.CalculateModifiers().MilestoneBonus);
        }

        private bool HasNextMilestone(int totalDiceCount)
        {
            return EconomyCalculator.CalculateNextMilestoneDiceCount(totalDiceCount, _milestone) <= _maxDiceCount;
        }

        private void RunBelt(float travelledPixels)
        {
            _beltTravel = travelledPixels;
            _belt.ShowTravel(travelledPixels);
        }

        private void ShowOpenFlash(float alpha)
        {
            _openFlash.enabled = alpha > 0f;
            Color color = _openFlash.color;
            color.a = alpha;
            _openFlash.color = color;
        }
    }
}
