using System;
using DG.Tweening;
using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 주사위가 쌓일 때는 틱이, 보너스 줄이 붙을 때는 드르릉 소리가 한 음씩 올라가고, 짧은 정적 뒤 확인음으로 끝난다. 다음 굴림은 처음 음부터 다시 오른다.
    // 목표를 넘긴 굴림의 마지막 소리는 IPerfectHit이 낸다.
    public sealed class RollScoreSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _tickSfx;
        [Tooltip("보너스 줄(족보·배수)이 하나 붙을 때마다.")]
        [SerializeField] private SfxData _bonusSfx;
        [Tooltip("배수 줄(xN)에서 숫자가 치솟는 소리의 한 음(띠링). 음을 올려 가며 이어 쳐서 보너스 소리에 겹친다.")]
        [SerializeField] private SfxData _multiplierRiseSfx;
        [Tooltip("족보 줄에서 보너스 소리 밑에 깔리는 화음.")]
        [SerializeField] private SfxData _comboSfx;
        [SerializeField] private SfxData _finalSfx;
        [Tooltip("목표를 넘기지 못한 최종 점수에서 확인음 밑에 깔린다.")]
        [SerializeField] private SfxData _finalJumpSfx;
        [SerializeField] private SfxData _coinSfx;
        [SerializeField] private PitchLadderData _scoreLadder;
        [Tooltip("ComboTable의 연출 단계(시안 → 초록 → 마젠타 → 노랑)마다 화음을 올린다.")]
        [SerializeField] private PitchLadderData _comboTierLadder;
        [SerializeField] private PitchLadderData _coinLadder;
        [SerializeField, Min(1)] private int _maxCoinNotes = 5;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private ISfxPlayer _sfxPlayer;
        private IRollScoreEvents _scoreEvents;
        private ComboTable _comboTable;
        private Sequence _riseSequence;
        private int _coinStep;

        public void Construct(ISfxPlayer sfxPlayer, IRollScoreEvents scoreEvents, ComboTable comboTable)
        {
            _comboTable = comboTable;
            _sfxPlayer = sfxPlayer;
            _scoreEvents = scoreEvents;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _scoreEvents.OnScoreStarted += RestartCoinLadder;
            _scoreEvents.OnDiceStepShown += PlayTick;
            _scoreEvents.OnBonusShown += PlayBonus;
            _scoreEvents.OnFinalGoldShown += PlayFinal;
            _scoreEvents.OnCoinArrived += PlayCoin;
        }

        protected override void Unsubscribe()
        {
            _scoreEvents.OnScoreStarted -= RestartCoinLadder;
            _scoreEvents.OnDiceStepShown -= PlayTick;
            _scoreEvents.OnBonusShown -= PlayBonus;
            _scoreEvents.OnFinalGoldShown -= PlayFinal;
            _scoreEvents.OnCoinArrived -= PlayCoin;
            _riseSequence?.Kill();
        }

        private static bool IsNoteDue(int arrivedCount, int totalCount, int maxNotes)
        {
            int noteCount = Mathf.Min(maxNotes, totalCount);
            return arrivedCount * noteCount / totalCount > (arrivedCount - 1) * noteCount / totalCount;
        }

        private void RestartCoinLadder()
        {
            _coinStep = 0;
        }

        private void PlayTick(int diceStepIndex)
        {
            _sfxPlayer.PlaySfx(_tickSfx, _scoreLadder.ShapeAtStep(diceStepIndex));
        }

        private void PlayBonus(int bonusIndex, ScoreBonus bonus, float secondsUntilNext)
        {
            ScoreBonusTimings timings = _syncTimings.ScoreBonus;
            StopBonus();
            _sfxPlayer.PlaySfx(_bonusSfx, timings.ShapeAtRow(bonusIndex), timings.SpanOfBeats(timings.CountBeatsThatFit(bonusIndex, secondsUntilNext)));
            if (bonus.IsCombo)
            {
                _sfxPlayer.PlaySfx(_comboSfx, _comboTierLadder.ShapeAtStep(Array.IndexOf(_comboTable.Tiers, bonus.Tier)));
                return;
            }

            PlayMultiplierRise(bonusIndex, secondsUntilNext);
        }

        // 첫 음은 드르릉의 첫 박과 같은 프레임에 나야 해서 시퀀스에 넣지 않고 바로 낸다.
        private void PlayMultiplierRise(int bonusIndex, float secondsUntilNext)
        {
            ScoreBonusTimings timings = _syncTimings.ScoreBonus;
            _sfxPlayer.PlaySfx(_multiplierRiseSfx, timings.RiseShapeAt(bonusIndex, 0));
            _riseSequence = DOTween.Sequence();
            int noteCount = timings.CountRiseNotesThatFit(bonusIndex, secondsUntilNext);
            for (int noteIndex = 1; noteIndex < noteCount; noteIndex++)
            {
                SfxShape noteShape = timings.RiseShapeAt(bonusIndex, noteIndex);
                _riseSequence.InsertCallback(noteIndex * timings.RiseNoteSecondsAtRow(bonusIndex), () => _sfxPlayer.PlaySfx(_multiplierRiseSfx, noteShape));
            }
        }

        // 띠링의 여운과 배속에서 밀린 소리가 다음 줄이나 최종 점수를 덮지 않게 끊는다.
        private void StopBonus()
        {
            _riseSequence?.Kill();
            _sfxPlayer.StopSfx(_bonusSfx);
            _sfxPlayer.StopSfx(_multiplierRiseSfx);
        }

        private void PlayFinal(bool isGoalReached)
        {
            StopBonus();
            if (!isGoalReached)
            {
                _sfxPlayer.PlaySfx(_finalSfx);
                _sfxPlayer.PlaySfx(_finalJumpSfx);
            }
        }

        private void PlayCoin(int arrivedCount, int totalCount)
        {
            if (IsNoteDue(arrivedCount, totalCount, _maxCoinNotes))
            {
                _sfxPlayer.PlaySfx(_coinSfx, _coinLadder.ShapeAtStep(_coinStep++));
            }
        }
    }
}
