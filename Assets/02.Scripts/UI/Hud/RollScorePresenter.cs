using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using Game.Outgame.Record;
using UnityEngine;

namespace Game.UI
{
    // 기획서 4절 SCORING → PAYOUT 연출 순서: 주사위가 SUM에 쌓인다 → 보너스 줄이 약한 것부터 하나씩 늘어난다 → 짧은 정적 → 최종값 → 동전이 총 재화로 날아간다.
    // 끝날 때까지 IsPresenting이 true라 RollFlow가 IDLE로 가지 않는다.
    public sealed class RollScorePresenter : ViewBase, IRollPresentation, IPayoutEvents, IRollScoreEvents
    {
        // 마지막 주사위의 눈 공개 틱과 첫 점수 틱이 겹쳐 들리지 않게 띄운다.
        private const float LeadSeconds = 0.1f;
        private const float FinalHoldSeconds = 0.25f;
        private const int CoinCount = 10;
        private const float CoinSpreadSeconds = 0.25f;
        private const float CoinFlightSeconds = 0.45f;
        private const float PayoutSeconds = CoinSpreadSeconds + CoinFlightSeconds;
        private const float ReservedSeconds = LeadSeconds + FinalHoldSeconds + PayoutSeconds;
        private const float DicePanelShake = 0.5f;
        private const float BonusPanelShake = 1.5f;
        private const float BonusScreenShake = 0.05f;
        // 배수가 작아도 뒤쪽 줄일수록 이만큼은 세게 튄다.
        private const float LastBonusStrength = 0.6f;
        // 첫 박보다 작게 튀어야 줄이 새로 나오는 순간이 묻히지 않는다.
        private const float RepeatedBeatStrength = 0.5f;
        private const float MaxRollUpSeconds = 0.25f;
        private const float FinalPanelShake = 2f;
        private const float FinalScreenShake = 0.08f;
        private const float MinDiePopStrength = 0.8f;
        private const float MaxDiePopStrength = 1.6f;
        private const int SumRowCount = 1;
        private const string AddedPointsPrefix = "+";

        [SerializeField] private RectTransform _coinTarget;
        [SerializeField] private ScoreBonusStackView _bonusStack;
        [SerializeField] private Color _lineColor = new Color(0f, 0.94f, 1f);
        [SerializeField] private Color _itemLineColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color _addedPointsColor = new Color(1f, 0.95f, 0.6f);
        [SerializeField] private ScoreStepTiming _timing = new ScoreStepTiming();
        [SerializeField] private SfxSyncTimings _syncTimings;

        private RollService _rollService;
        private IRollFlowEvents _rollFlow;
        private IDiceTubPoses _poses;
        private IDiePopper _diePopper;
        private IFloatingTextSpawner _floatingTextSpawner;
        private IFlyingIconSpawner _flyingIconSpawner;
        private IGameFeel _gameFeel;
        private IPerfectHit _perfectHit;
        private RecordGoalManager _recordGoalManager;
        private RollResultView _rollResultView;
        private ScoreBonusCollector _bonusCollector;
        private Sequence _presentationSequence;
        private double _goalScore;
        private int _arrivedCoinCount;

        public event Action<double, float> OnPayoutStarted;

        public event Action OnScoreStarted;

        public event Action<int> OnDiceStepShown;

        public event Action<int, ScoreBonus, float> OnBonusShown;

        public event Action<bool> OnFinalGoldShown;

        public event Action<int, int> OnCoinArrived;

        public bool IsPresenting { get; private set; }

        public void Construct(
            RollService rollService,
            IRollFlowEvents rollFlow,
            IDiceTubPoses poses,
            IDiePopper diePopper,
            ComboTable comboTable,
            RecordGoalManager recordGoalManager,
            IFlyingIconSpawner flyingIconSpawner,
            IFloatingTextSpawner floatingTextSpawner,
            IGameFeel gameFeel,
            IPerfectHit perfectHit,
            RollResultView rollResultView)
        {
            _rollService = rollService;
            _rollFlow = rollFlow;
            _poses = poses;
            _diePopper = diePopper;
            _recordGoalManager = recordGoalManager;
            _flyingIconSpawner = flyingIconSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            _gameFeel = gameFeel;
            _perfectHit = perfectHit;
            _rollResultView = rollResultView;
            _bonusCollector = new ScoreBonusCollector(comboTable, _itemLineColor);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _goalScore = _recordGoalManager.NextGoal;
            _rollService.OnRollCompleted += PresentRoll;
            _rollFlow.OnPhaseChanged += FoldBonusStackOnToss;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollCompleted -= PresentRoll;
            _rollFlow.OnPhaseChanged -= FoldBonusStackOnToss;
            _presentationSequence?.Kill();
            IsPresenting = false;
        }

        private void PresentRoll(RollResult result)
        {
            _presentationSequence?.Kill();
            IsPresenting = true;
            List<ScoreStep> diceSteps = ScoreStepBuilder.BuildDiceSteps(result, OrderDiceFromLeft(result.RolledDice.Count), _timing.CountDiceStepsThatFit());
            List<ScoreStep> bonusSteps = ScoreStepBuilder.BuildBonusSteps(result.DiceScoreSum, _bonusCollector.CollectBonuses(result));
            List<BreakdownLine> grantLines = CreateDiceGrantLines(result.DiceGrant);
            float[] intervals = _timing.CalculateIntervals(diceSteps.Count, bonusSteps.Count, ReservedSeconds);

            _rollResultView.BeginRoll();
            _bonusStack.BeginRoll(SumRowCount + grantLines.Count + bonusSteps.Count);
            OnScoreStarted?.Invoke();

            _presentationSequence = DOTween.Sequence().AppendInterval(LeadSeconds);
            for (int stepIndex = 0; stepIndex < diceSteps.Count; stepIndex++)
            {
                int diceIndex = stepIndex;
                float waitSeconds = intervals[stepIndex];
                _presentationSequence.AppendCallback(() => ShowDiceStep(diceSteps[diceIndex], diceIndex, waitSeconds));
                if (stepIndex == diceSteps.Count - 1)
                {
                    _presentationSequence.AppendCallback(() => ShowDiceGrantLines(grantLines));
                }

                _presentationSequence.AppendInterval(waitSeconds);
            }

            for (int stepIndex = 0; stepIndex < bonusSteps.Count; stepIndex++)
            {
                AppendBonusStep(bonusSteps[stepIndex], stepIndex, bonusSteps.Count, intervals[diceSteps.Count + stepIndex]);
            }

            _presentationSequence
                .AppendCallback(() => ShowFinalGold(result.Gold))
                .AppendInterval(FinalHoldSeconds)
                .AppendCallback(() => FlyCoins(result.Gold))
                .AppendInterval(PayoutSeconds)
                .AppendCallback(FinishPresentation);
        }

        // 줄이 나온 뒤에도 드르릉 소리의 남은 박마다 줄과 숫자를 다시 튀긴다.
        private void AppendBonusStep(ScoreStep step, int bonusIndex, int bonusCount, float waitSeconds)
        {
            float intensity = ScoreIntensity.Calculate(step.RunningScore, _goalScore);
            float strength = Mathf.Max(ScoreIntensity.CalculateGrowth(step.Growth), LastBonusStrength * (bonusIndex + 1) / bonusCount);
            float firstBeatTime = _presentationSequence.Duration();
            float beatSeconds = _syncTimings.ScoreBonus.BeatSecondsAtRow(bonusIndex);
            int beatCount = _syncTimings.ScoreBonus.CountBeatsThatFit(bonusIndex, waitSeconds);
            _presentationSequence.AppendCallback(() =>
            {
                OnBonusShown?.Invoke(bonusIndex, step.Bonus, waitSeconds);
                ShowBonusStep(step, intensity, strength, waitSeconds);
            });
            _presentationSequence.AppendInterval(waitSeconds);
            for (int beat = 1; beat < beatCount; beat++)
            {
                _presentationSequence.InsertCallback(firstBeatTime + (beat * beatSeconds), () => RepeatBonusBeat(intensity, strength * RepeatedBeatStrength));
            }
        }

        private List<int> OrderDiceFromLeft(int diceCount)
        {
            var dieOrder = new List<int>(diceCount);
            for (int dieIndex = 0; dieIndex < diceCount; dieIndex++)
            {
                dieOrder.Add(dieIndex);
            }

            dieOrder.Sort((left, right) => _poses.GetDiePose(left).Position.x.CompareTo(_poses.GetDiePose(right).Position.x));
            return dieOrder;
        }

        private List<BreakdownLine> CreateDiceGrantLines(DiceGrant diceGrant)
        {
            var lines = new List<BreakdownLine>();
            if (diceGrant.AddedDiceIds.Count > 0)
            {
                lines.Add(new BreakdownLine("GENESIS", "+" + diceGrant.AddedDiceIds.Count + " DICE", _lineColor));
            }

            if (diceGrant.Promotions.Count > 0)
            {
                lines.Add(new BreakdownLine("RANK UP", diceGrant.Promotions.Count.ToString(), _lineColor));
            }

            return lines;
        }

        private void ShowDiceStep(ScoreStep step, int diceStepIndex, float waitSeconds)
        {
            float intensity = ScoreIntensity.Calculate(step.RunningScore, _goalScore);
            OnDiceStepShown?.Invoke(diceStepIndex);
            _rollResultView.AddDiceScore(step.RunningScore, intensity, Mathf.Min(waitSeconds, MaxRollUpSeconds));
            _rollResultView.Shake(DicePanelShake * intensity);
            _bonusStack.ShowSum(step.RunningScore, 0f);
            PopDice(step, intensity);
        }

        // 점수에 영향이 없는 줄이라 마지막 주사위와 함께 조용히 붙인다.
        private void ShowDiceGrantLines(List<BreakdownLine> grantLines)
        {
            foreach (BreakdownLine line in grantLines)
            {
                _bonusStack.AddRow(line, 0f);
            }
        }

        private void ShowBonusStep(ScoreStep step, float intensity, float strength, float waitSeconds)
        {
            _bonusStack.AddRow(step.Bonus.Line, strength);
            _rollResultView.RaiseScore(step.RunningScore, intensity, strength, Mathf.Min(waitSeconds, MaxRollUpSeconds));
            _rollResultView.Shake(Mathf.Max(BonusPanelShake * strength, step.Bonus.Tier.Shake));
            _gameFeel.AddScreenShake(BonusScreenShake * strength);
            if (step.Bonus.Tier.Flash)
            {
                _rollResultView.Flash();
            }
        }

        private void RepeatBonusBeat(float intensity, float strength)
        {
            _bonusStack.BounceLastRow(strength);
            _rollResultView.KickScore(intensity, strength);
        }

        private void PopDice(ScoreStep step, float intensity)
        {
            float popStrength = Mathf.Lerp(MinDiePopStrength, MaxDiePopStrength, intensity);
            float positionSumX = 0f;
            float topY = float.MinValue;
            foreach (int dieIndex in step.DieIndices)
            {
                _diePopper.PopDie(dieIndex, popStrength);
                DiePose pose = _poses.GetDiePose(dieIndex);
                positionSumX += pose.Position.x;
                topY = Mathf.Max(topY, pose.Position.y + pose.Size);
            }

            // 여러 개를 묶은 스텝에서 가운데에 띄우면 흰 주사위에 묻혀서 묶음의 맨 위에 띄운다.
            string addedPoints = AddedPointsPrefix + NumberFormatter.Format(step.AddedPoints);
            _floatingTextSpawner.ShowText(addedPoints, _addedPointsColor, new Vector2(positionSumX / step.DieIndices.Count, topY));
        }

        private void ShowFinalGold(double gold)
        {
            float intensity = ScoreIntensity.Calculate(gold, _goalScore);
            bool isGoalReached = gold >= _goalScore;
            OnFinalGoldShown?.Invoke(isGoalReached);
            _rollResultView.ShowFinalGold(gold, intensity);
            _rollResultView.Shake(FinalPanelShake * intensity);
            _bonusStack.BounceAll(intensity);
            if (isGoalReached)
            {
                _perfectHit.PlayPerfectHit();
                return;
            }

            _gameFeel.AddScreenShake(FinalScreenShake * intensity);
        }

        private void FlyCoins(double gold)
        {
            OnPayoutStarted?.Invoke(gold, PayoutSeconds);
            if (gold <= 0)
            {
                return;
            }

            _arrivedCoinCount = 0;
            for (int coinIndex = 0; coinIndex < CoinCount; coinIndex++)
            {
                float delaySeconds = CoinSpreadSeconds * coinIndex / CoinCount;
                _flyingIconSpawner.FlyIcon(FlyingIconKind.Coin, _rollResultView.RollGoldPosition, _coinTarget.position, delaySeconds, CoinFlightSeconds, NotifyCoinArrived);
            }
        }

        private void NotifyCoinArrived()
        {
            _arrivedCoinCount++;
            OnCoinArrived?.Invoke(_arrivedCoinCount, CoinCount);
        }

        // 던진 주사위가 줄 패널에 가리지 않게 다음 토스 때 접는다.
        private void FoldBonusStackOnToss(RollPhase phase)
        {
            if (phase == RollPhase.Settling)
            {
                _bonusStack.FoldUp();
            }
        }

        // 이번 굴림으로 목표를 넘겼으면 다음 굴림부터 새 목표로 센다. 그래서 돌파 연출은 한 번만 나온다.
        private void FinishPresentation()
        {
            _goalScore = _recordGoalManager.NextGoal;
            IsPresenting = false;
        }

        private void OnDestroy()
        {
            _presentationSequence?.Kill();
        }
    }
}
