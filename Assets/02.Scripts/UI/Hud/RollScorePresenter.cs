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
    // 기획서 4절 SCORING → PAYOUT 연출 순서: 주사위가 아랫줄부터 SUM에 쌓인다 → 보너스 줄이 약한 것부터 하나씩 늘어난다 → 짧은 정적 → 최종값 → 정산(PayoutPresenter).
    // 끝날 때까지 IsPresenting이 true라 RollFlow가 IDLE로 가지 않는다.
    public sealed class RollScorePresenter : ViewBase, IRollPresentation, IRollScoreEvents
    {
        // 마지막 주사위의 눈 공개 틱과 첫 점수 틱이 겹쳐 들리지 않게 띄운다.
        private const float LeadSeconds = 0.1f;
        private const float FinalHoldSeconds = 0.2f;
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
        private const int SumRowCount = 1;

        [SerializeField] private ScoreBonusStackView _bonusStack;
        [SerializeField] private DiceScoreEffects _diceScoreEffects;
        [SerializeField] private PayoutPresenter _payoutPresenter;
        [SerializeField] private ScoreFireEffects _scoreFireEffects;
        [SerializeField] private Color _lineColor = new Color(0f, 0.94f, 1f);
        [SerializeField] private Color _itemLineColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private DiceScoreGrouping _diceGrouping = new DiceScoreGrouping();
        [SerializeField] private ScoreStepTiming _timing = new ScoreStepTiming();
        [SerializeField] private SfxSyncTimings _syncTimings;

        private RollService _rollService;
        private IRollFlowEvents _rollFlow;
        private IDiceTubPoses _poses;
        private IGameFeel _gameFeel;
        private IPerfectHit _perfectHit;
        private RecordGoalManager _recordGoalManager;
        private RollResultView _rollResultView;
        private IEndingScreen _endingScreen;
        private ScoreBonusCollector _bonusCollector;
        private Sequence _presentationSequence;
        private double _goalScore;

        public event Action<int, int> OnDiceStepShown;

        public event Action<int, ScoreBonus, float> OnBonusShown;

        public event Action<bool> OnFinalGoldShown;

        public bool IsPresenting { get; private set; }

        public void Construct(
            RollService rollService,
            IRollFlowEvents rollFlow,
            IDiceTubPoses poses,
            ComboTable comboTable,
            RecordGoalManager recordGoalManager,
            IGameFeel gameFeel,
            IPerfectHit perfectHit,
            RollResultView rollResultView,
            IEndingScreen endingScreen)
        {
            _rollService = rollService;
            _rollFlow = rollFlow;
            _poses = poses;
            _recordGoalManager = recordGoalManager;
            _gameFeel = gameFeel;
            _perfectHit = perfectHit;
            _rollResultView = rollResultView;
            _endingScreen = endingScreen;
            _bonusCollector = new ScoreBonusCollector(comboTable, _itemLineColor);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _goalScore = _recordGoalManager.NextGoal;
            _rollService.OnRollCompleted += PresentRoll;
            _rollFlow.OnPhaseChanged += FoldBonusStackOnToss;
            _scoreFireEffects.OnIgnited += _rollResultView.BurnGold;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollCompleted -= PresentRoll;
            _rollFlow.OnPhaseChanged -= FoldBonusStackOnToss;
            _scoreFireEffects.OnIgnited -= _rollResultView.BurnGold;
            _presentationSequence?.Kill();
            IsPresenting = false;
        }

        private void PresentRoll(RollResult result)
        {
            _presentationSequence?.Kill();
            IsPresenting = true;
            List<ScoreStep> diceSteps = ScoreStepBuilder.BuildDiceSteps(result, _diceGrouping.GroupDice(_poses, result.RolledDice.Count));
            List<ScoreStep> bonusSteps = ScoreStepBuilder.BuildBonusSteps(result.DiceScoreSum, _bonusCollector.CollectBonuses(result));
            List<BreakdownLine> grantLines = CreateDiceGrantLines(result.DiceGrant);
            float goldIntensity = ScoreIntensity.Calculate(result.Gold, _goalScore);
            float payoutSeconds = _payoutPresenter.CalculateSeconds(goldIntensity);
            float[] intervals = _timing.CalculateIntervals(diceSteps.Count, bonusSteps.Count, LeadSeconds + FinalHoldSeconds + payoutSeconds);

            _rollResultView.BeginRoll();
            _bonusStack.BeginRoll(SumRowCount + grantLines.Count + bonusSteps.Count);
            _diceScoreEffects.BeginRoll(result, diceSteps.Count);

            _presentationSequence = DOTween.Sequence().AppendInterval(LeadSeconds);
            for (int stepIndex = 0; stepIndex < diceSteps.Count; stepIndex++)
            {
                int diceIndex = stepIndex;
                float waitSeconds = intervals[stepIndex];
                _presentationSequence.AppendCallback(() => ShowDiceStep(diceSteps[diceIndex], diceIndex, diceSteps.Count, waitSeconds));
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
                .AppendCallback(() => PayOutUnlessEnding(result.Gold, goldIntensity))
                .AppendInterval(payoutSeconds)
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

        private void ShowDiceStep(ScoreStep step, int diceStepIndex, int diceStepCount, float waitSeconds)
        {
            float intensity = ScoreIntensity.Calculate(step.RunningScore, _goalScore);
            OnDiceStepShown?.Invoke(diceStepIndex, diceStepCount);
            _rollResultView.AddDiceScore(step.RunningScore, intensity, Mathf.Min(waitSeconds, MaxRollUpSeconds));
            _rollResultView.Shake(DicePanelShake * intensity);
            _bonusStack.ShowSum(step.RunningScore, 0f);
            _diceScoreEffects.ShowDiceScored(step.DieIndices, intensity);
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
            _scoreFireEffects.FeedFire(step.RunningScore);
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
                _scoreFireEffects.BlazeUp();
                _perfectHit.PlayPerfectHit();
                return;
            }

            _scoreFireEffects.FeedFire(gold);
            _gameFeel.AddScreenShake(FinalScreenShake * intensity);
        }

        // 클리어한 굴림은 동전을 날리지 않고, 불타는 점수를 그 시간만큼 보여 준 뒤 엔딩으로 넘어간다.
        private void PayOutUnlessEnding(double gold, float intensity)
        {
            if (!_endingScreen.IsRollBlocked)
            {
                _payoutPresenter.PayOut(gold, intensity);
            }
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
            _scoreFireEffects.FinishRoll();
            if (_endingScreen.IsRollBlocked)
            {
                _payoutPresenter.SkipPayout();
            }

            IsPresenting = false;
        }

        private void OnDestroy()
        {
            _presentationSequence?.Kill();
        }
    }
}
