using System.Globalization;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Ingame;
using Game.Outgame.Record;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // THIS ROLL 간판 밑의 JACKPOT 전광판. 한 번의 굴림 목표와 최고 기록을 자릿수만큼의 전구로 보여 준다.
    // 기록은 굴림이 끝나는 순간 바뀌지만, 점수 연출이 먼저 답을 보여 주도록 연출이 끝난 뒤(IDLE)에 갱신한다.
    public sealed class JackpotBoardView : ViewBase
    {
        [SerializeField] private TMP_Text _goalText;
        [SerializeField] private TMP_Text _bestRollText;
        [Tooltip("{0}에 금액이 들어간다.")]
        [SerializeField] private string _goalPattern = "JACKPOT {0}";
        [SerializeField] private string _bestRollPattern = "BEST {0}";
        [SerializeField] private JackpotBulbRowView _bulbRow;
        [SerializeField] private JackpotBoardSfx _sfx;
        [Tooltip("NEW BEST!가 뜨는 동안 숨는 목표·기록 글자.")]
        [SerializeField] private CanvasGroup _recordTexts;

        [Header("새 기록")]
        [SerializeField] private RectTransform _newBestSign;
        [SerializeField] private RectTransform _board;
        [SerializeField, Min(0.05f)] private float _newBestSeconds = 0.8f;
        [Tooltip("전구 수가 그대로일 때.")]
        [SerializeField, Min(0.05f)] private float _shortNewBestSeconds = 0.4f;
        [SerializeField, Min(1f)] private float _newBestPeakScale = 1.45f;
        [SerializeField, Min(1f)] private float _boardPeakScale = 1.07f;
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.4f;

        [Header("목표가 가까울 때")]
        [SerializeField] private Image _hotBoard;
        [SerializeField, Min(1)] private int _hotBulbCount = 15;

        private RecordGoalManager _recordGoalManager;
        private IRollFlowEvents _rollEvents;
        private double _shownBest;
        private double _shownGoal;
        private bool _isHot;
        private Sequence _celebrating;

        public void Construct(RecordGoalManager recordGoalManager, IRollFlowEvents rollEvents, ISfxPlayer sfxPlayer)
        {
            _recordGoalManager = recordGoalManager;
            _rollEvents = rollEvents;
            _sfx.Construct(sfxPlayer);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnPhaseChanged += CelebrateNewBestWhenIdle;
            ShowRecordInstantly();
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnPhaseChanged -= CelebrateNewBestWhenIdle;
            _celebrating?.Kill();
        }

        private void CelebrateNewBestWhenIdle(RollPhase phase)
        {
            if (phase != RollPhase.Idle || _recordGoalManager.BestRollGold <= _shownBest)
            {
                return;
            }

            // 앞 연출이 남아 있어도(빠른 굴림) 그 연출이 끝났을 때의 모습에서 이어 간다.
            _celebrating?.Kill();
            bool wasHot = _isHot;
            ShowRecord(_shownBest, _shownGoal);
            CelebrateNewBest(_recordGoalManager.BestRollGold, wasHot);
        }

        private void CelebrateNewBest(double newBest, bool wasHot)
        {
            int previousLitCount = CountLitBulbs(_shownBest, _shownGoal);
            int litCount = CountLitBulbs(newBest, _shownGoal);
            _shownBest = newBest;
            WriteBestRoll(newBest);

            bool hasNewBulbs = litCount > previousLitCount;
            float lightUpSeconds = _bulbRow.LightUpTo(litCount, _sfx.PlayBulbOn);
            float visibleSeconds = hasNewBulbs ? Mathf.Max(_newBestSeconds, lightUpSeconds) : _shortNewBestSeconds;
            ShowNewBestSign(true);
            _sfx.PlayNewBest();
            _celebrating = DOTween.Sequence()
                .Append(ScalePulse.PlayBounce(_newBestSign, 1f, _newBestPeakScale, _popSeconds))
                .Insert(0f, ScalePulse.PlayBounce(_board, 1f, _boardPeakScale, _popSeconds))
                .InsertCallback(lightUpSeconds, () =>
                {
                    ShowHeat(litCount);
                    if (_isHot && !wasHot)
                    {
                        _sfx.PlayBoardHot();
                    }
                })
                .InsertCallback(visibleSeconds, ShowRecordInstantly)
                .SetUpdate(true);
        }

        // 목표를 넘었으면 전구가 다 켜진 모습을 보여 준 뒤, 여기서 다음 목표로 바뀐다.
        private void ShowRecordInstantly()
        {
            ShowRecord(_recordGoalManager.BestRollGold, _recordGoalManager.NextGoal);
        }

        private void ShowRecord(double bestRollGold, double goal)
        {
            _shownBest = bestRollGold;
            _shownGoal = goal;
            _goalText.text = string.Format(CultureInfo.InvariantCulture, _goalPattern, NumberFormatter.Format(goal));
            WriteBestRoll(bestRollGold);
            int litCount = CountLitBulbs(bestRollGold, goal);
            _bulbRow.Show(EconomyCalculator.CalculatePowerOfTen(goal), litCount);
            ShowHeat(litCount);
            ShowNewBestSign(false);
            _newBestSign.localScale = Vector3.one;
            _board.localScale = Vector3.one;
        }

        private void WriteBestRoll(double bestRollGold)
        {
            _bestRollText.text = string.Format(CultureInfo.InvariantCulture, _bestRollPattern, NumberFormatter.Format(bestRollGold));
        }

        private void ShowNewBestSign(bool isShown)
        {
            _newBestSign.gameObject.SetActive(isShown);
            _recordTexts.alpha = isShown ? 0f : 1f;
        }

        private void ShowHeat(int litCount)
        {
            _isHot = litCount >= _hotBulbCount;
            _hotBoard.enabled = _isHot;
            _bulbRow.SetFlowing(_isHot);
        }

        private static int CountLitBulbs(double bestRollGold, double goal)
        {
            int bulbCount = EconomyCalculator.CalculatePowerOfTen(goal);
            return bestRollGold >= goal ? bulbCount : Mathf.Min(bulbCount, EconomyCalculator.CalculatePowerOfTen(bestRollGold));
        }
    }
}
