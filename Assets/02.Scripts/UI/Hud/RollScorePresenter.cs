using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 기획서 4절 SCORING → PAYOUT 연출 순서:
    // 점(pip)이 주사위에서 이번 굴림 숫자로 날아가며 SUM이 오른다 → 내역 줄이 한 줄씩 펼쳐진다(족보는 단계 색·흔들림·플래시)
    // → 최종값 점프 → 동전이 총 재화로 날아간다. 끝날 때까지 IsPresenting이 true라 RollFlow가 IDLE로 가지 않는다.
    public sealed class RollScorePresenter : ViewBase, IRollPresentation, IPayoutEvents, IRollScoreEvents
    {
        private const int MaxPipCount = 30;
        private const float PipSpreadSeconds = 0.45f;
        private const float PipFlightSeconds = 0.3f;
        private const float LineIntervalSeconds = 0.08f;
        private const float FinalHoldSeconds = 0.25f;
        private const int CoinCount = 10;
        private const float CoinSpreadSeconds = 0.25f;
        private const float CoinFlightSeconds = 0.45f;

        [SerializeField] private Canvas _hudCanvas;
        [SerializeField] private RectTransform _coinTarget;
        [SerializeField] private Color _lineColor = new Color(0f, 0.94f, 1f);
        [SerializeField] private Color _itemLineColor = new Color(1f, 0.84f, 0.2f);

        private readonly List<BreakdownLine> _lines = new List<BreakdownLine>();
        private RollService _rollService;
        private IDiceTubPoses _poses;
        private ComboTable _comboTable;
        private IFlyingIconSpawner _flyingIconSpawner;
        private RollResultView _rollResultView;
        private Camera _worldCamera;
        private Sequence _presentationSequence;
        private int _arrivedPipCount;
        private int _arrivedCoinCount;

        public event Action<double, float> OnPayoutStarted;

        public event Action OnScoreStarted;

        public event Action<int, int> OnPipArrived;

        public event Action<BreakdownLine> OnLineShown;

        public event Action OnFinalGoldShown;

        public event Action<int, int> OnCoinArrived;

        public bool IsPresenting { get; private set; }

        public void Construct(
            RollService rollService,
            IDiceTubPoses poses,
            ComboTable comboTable,
            IFlyingIconSpawner flyingIconSpawner,
            RollResultView rollResultView,
            Camera worldCamera)
        {
            _rollService = rollService;
            _poses = poses;
            _comboTable = comboTable;
            _flyingIconSpawner = flyingIconSpawner;
            _rollResultView = rollResultView;
            _worldCamera = worldCamera;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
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

            int pipCount = FlyPips(result);
            BuildBreakdownLines(result);

            _presentationSequence = DOTween.Sequence().AppendInterval(pipCount > 0 ? PipSpreadSeconds + PipFlightSeconds : 0f);
            foreach (BreakdownLine line in _lines)
            {
                _presentationSequence.AppendCallback(() => ShowLine(line)).AppendInterval(LineIntervalSeconds);
            }

            _presentationSequence
                .AppendCallback(() => ShowFinalGold(result.Gold))
                .AppendInterval(FinalHoldSeconds)
                .AppendCallback(() => FlyCoins(result.Gold))
                .AppendInterval(CoinSpreadSeconds + CoinFlightSeconds)
                .AppendCallback(FinishPresentation);
        }

        // 주사위마다 눈 개수만큼 점을 내되, 전체를 MaxPipCount개로 고르게 줄여 뽑는다.
        private int FlyPips(RollResult result)
        {
            IReadOnlyList<RolledDie> rolledDice = result.RolledDice;
            int totalFaces = 0;
            foreach (RolledDie rolledDie in rolledDice)
            {
                totalFaces += rolledDie.Face;
            }

            int pipCount = Math.Min(MaxPipCount, totalFaces);
            _arrivedPipCount = 0;
            int dieIndex = 0;
            int facesBeforeDie = 0;
            for (int pipIndex = 0; pipIndex < pipCount; pipIndex++)
            {
                int faceOrder = pipIndex * totalFaces / pipCount;
                while (faceOrder >= facesBeforeDie + rolledDice[dieIndex].Face)
                {
                    facesBeforeDie += rolledDice[dieIndex].Face;
                    dieIndex++;
                }

                float delaySeconds = PipSpreadSeconds * pipIndex / pipCount;
                Vector3 from = ConvertDieToCanvas(dieIndex);
                _flyingIconSpawner.FlyIcon(FlyingIconKind.Pip, from, _rollResultView.RollGoldPosition, delaySeconds, PipFlightSeconds, () => ShowPipArrived(result.DiceScoreSum, pipCount));
            }

            return pipCount;
        }

        private void ShowPipArrived(double diceScoreSum, int pipCount)
        {
            _arrivedPipCount++;
            _rollResultView.ShowRunningGold(Math.Floor(diceScoreSum * _arrivedPipCount / pipCount));
            OnPipArrived?.Invoke(_arrivedPipCount, pipCount);
        }

        private void BuildBreakdownLines(RollResult result)
        {
            _lines.Clear();
            AddLine("SUM " + NumberFormatter.Format(result.DiceScoreSum));
            foreach (ComboHit combo in result.Combos)
            {
                string hitCountSuffix = combo.HitCount > 1 ? " x" + combo.HitCount : string.Empty;
                ComboTier tier = _comboTable.FindTier(combo.Bonus);
                string line = combo.Combo.Name + hitCountSuffix + " +" + NumberFormatter.FormatMultiplier(combo.Bonus);
                _lines.Add(new BreakdownLine(line, ParseColor(tier.Color), tier));
            }

            AddLine("COMBO x" + NumberFormatter.FormatMultiplier(result.ComboMultiplier));
            AddLine("GOLD x" + NumberFormatter.FormatMultiplier(result.GoldMultiplier));
            AddLine("MILESTONE x" + NumberFormatter.FormatMultiplier(result.MilestoneMultiplier));
            if (result.Shake.IsCharged)
            {
                AddLine("SHAKE x" + NumberFormatter.FormatMultiplier(result.Shake.GoldMultiplier));
            }

            foreach (ItemTrigger trigger in result.ItemTriggers)
            {
                if (trigger.IsRollMultiplier)
                {
                    string line = trigger.Item.Name + " x" + NumberFormatter.FormatMultiplier(trigger.RollMultiplier);
                    _lines.Add(new BreakdownLine(line, _itemLineColor, null));
                }
            }

            if (result.DiceGrant.AddedDiceIds.Count > 0)
            {
                AddLine("GENESIS +" + result.DiceGrant.AddedDiceIds.Count + " DICE");
            }

            if (result.DiceGrant.Promotions.Count > 0)
            {
                AddLine("RANK UP " + result.DiceGrant.Promotions.Count);
            }
        }

        private void AddLine(string text)
        {
            _lines.Add(new BreakdownLine(text, _lineColor, null));
        }

        private void ShowLine(BreakdownLine line)
        {
            _rollResultView.AppendLine(line.Text, line.Color);
            OnLineShown?.Invoke(line);
            if (line.Tier == null)
            {
                return;
            }

            _rollResultView.Shake(line.Tier.Shake);
            if (line.Tier.Flash)
            {
                _rollResultView.Flash();
            }
        }

        private void ShowFinalGold(double gold)
        {
            _rollResultView.ShowFinalGold(gold);
            OnFinalGoldShown?.Invoke();
        }

        private void FlyCoins(double gold)
        {
            float payoutSeconds = CoinSpreadSeconds + CoinFlightSeconds;
            OnPayoutStarted?.Invoke(gold, payoutSeconds);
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

        private void FinishPresentation()
        {
            IsPresenting = false;
        }

        // 주사위 포즈는 원점에 놓인 통 기준 좌표라 월드 좌표로 그대로 쓴다.
        private Vector3 ConvertDieToCanvas(int dieIndex)
        {
            Vector3 screenPoint = _worldCamera.WorldToScreenPoint(_poses.GetDiePose(dieIndex).Position);
            var canvasRect = (RectTransform)_hudCanvas.transform;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screenPoint, _hudCanvas.worldCamera, out Vector3 canvasPoint);
            return canvasPoint;
        }

        private static Color ParseColor(string htmlColor)
        {
            return ColorUtility.TryParseHtmlString(htmlColor, out Color color) ? color : Color.white;
        }

        private void OnDestroy()
        {
            _presentationSequence?.Kill();
        }
    }
}
