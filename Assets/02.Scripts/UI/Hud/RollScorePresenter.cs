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
    // 기획서 4절 SCORING → PAYOUT 연출 순서: 주사위 → 족보 → 배수가 한 스텝씩 빨라지며 붙는다 → 짧은 정적 → 최종값 → 동전이 총 재화로 날아간다.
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
        private const float StepPanelShake = 0.5f;
        private const float FinalPanelShake = 2f;
        private const float FinalScreenShake = 0.08f;
        private const float MinDiePopStrength = 0.8f;
        private const float MaxDiePopStrength = 1.6f;
        private const string AddedPointsPrefix = "+";

        [SerializeField] private RectTransform _coinTarget;
        [SerializeField] private Color _lineColor = new Color(0f, 0.94f, 1f);
        [SerializeField] private Color _itemLineColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color _addedPointsColor = new Color(1f, 0.95f, 0.6f);
        [SerializeField] private ScoreStepTiming _timing = new ScoreStepTiming();

        private RollService _rollService;
        private IDiceTubPoses _poses;
        private IDiePopper _diePopper;
        private IFloatingTextSpawner _floatingTextSpawner;
        private IFlyingIconSpawner _flyingIconSpawner;
        private IGameFeel _gameFeel;
        private IPerfectHit _perfectHit;
        private RecordGoalManager _recordGoalManager;
        private RollResultView _rollResultView;
        private ScoreStepBuilder _stepBuilder;
        private Sequence _presentationSequence;
        private double _goalScore;
        private int _arrivedCoinCount;

        public event Action<double, float> OnPayoutStarted;

        public event Action OnScoreStarted;

        public event Action<int> OnScoreStepShown;

        public event Action<ComboTier> OnComboLineShown;

        public event Action<bool> OnFinalGoldShown;

        public event Action<int, int> OnCoinArrived;

        public bool IsPresenting { get; private set; }

        public void Construct(
            RollService rollService,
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
            _poses = poses;
            _diePopper = diePopper;
            _recordGoalManager = recordGoalManager;
            _flyingIconSpawner = flyingIconSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            _gameFeel = gameFeel;
            _perfectHit = perfectHit;
            _rollResultView = rollResultView;
            _stepBuilder = new ScoreStepBuilder(comboTable, _lineColor, _itemLineColor);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _goalScore = _recordGoalManager.NextGoal;
            _rollService.OnRollCompleted += PresentRoll;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollCompleted -= PresentRoll;
            _presentationSequence?.Kill();
            IsPresenting = false;
        }

        private void PresentRoll(RollResult result)
        {
            _presentationSequence?.Kill();
            IsPresenting = true;
            _rollResultView.BeginRoll();
            OnScoreStarted?.Invoke();

            List<ScoreStep> steps = _stepBuilder.BuildSteps(result, OrderDiceFromLeft(result.RolledDice.Count), _timing.CountStepsThatFit(ReservedSeconds));
            float[] intervals = _timing.CalculateIntervals(steps.Count, ReservedSeconds);

            _presentationSequence = DOTween.Sequence().AppendInterval(LeadSeconds);
            for (int stepIndex = 0; stepIndex < steps.Count; stepIndex++)
            {
                int shownIndex = stepIndex;
                bool isLastStep = stepIndex == steps.Count - 1;
                _presentationSequence
                    .AppendCallback(() => ShowStep(steps[shownIndex], shownIndex))
                    .AppendInterval(isLastStep ? _timing.SilenceSeconds : intervals[stepIndex]);
            }

            _presentationSequence
                .AppendCallback(() => ShowFinalGold(result.Gold))
                .AppendInterval(FinalHoldSeconds)
                .AppendCallback(() => FlyCoins(result.Gold))
                .AppendInterval(PayoutSeconds)
                .AppendCallback(FinishPresentation);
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

        private void ShowStep(ScoreStep step, int stepIndex)
        {
            float intensity = ScoreIntensity.Calculate(step.RunningScore, _goalScore);
            OnScoreStepShown?.Invoke(stepIndex);
            _rollResultView.ShowStep(step.ScoreSum, step.Multiplier, intensity);
            PopDice(step, intensity);

            float panelShake = StepPanelShake * intensity;
            foreach (BreakdownLine line in step.Lines)
            {
                _rollResultView.AppendLine(line.Text, line.Color);
                if (line.Tier == null)
                {
                    continue;
                }

                OnComboLineShown?.Invoke(line.Tier);
                panelShake = Mathf.Max(panelShake, line.Tier.Shake);
                if (line.Tier.Flash)
                {
                    _rollResultView.Flash();
                }
            }

            _rollResultView.Shake(panelShake);
        }

        private void PopDice(ScoreStep step, float intensity)
        {
            if (step.DieIndices.Count == 0)
            {
                return;
            }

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
