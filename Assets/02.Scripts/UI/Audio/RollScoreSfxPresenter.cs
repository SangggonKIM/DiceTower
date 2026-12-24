using System;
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
        [Tooltip("배수 줄(xN)에서 숫자가 치솟는 소리. 보너스 소리에 겹친다.")]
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

        private void PlayBonus(int bonusIndex, ScoreBonus bonus, int beatCount)
        {
            SfxShape raisedShape = _syncTimings.ScoreBonus.ShapeAtRow(bonusIndex);
            SfxSpan beatSpan = _syncTimings.ScoreBonus.SpanOfBeats(beatCount);
            StopBonus();
            _sfxPlayer.PlaySfx(_bonusSfx, raisedShape, beatSpan);
            if (bonus.IsCombo)
            {
                _sfxPlayer.PlaySfx(_comboSfx, _comboTierLadder.ShapeAtStep(Array.IndexOf(_comboTable.Tiers, bonus.Tier)));
                return;
            }

            _sfxPlayer.PlaySfx(_multiplierRiseSfx, raisedShape, beatSpan);
        }

        // 배속에서는 줄이 소리보다 빨리 나오므로 앞줄 소리를 끊고 새로 낸다.
        private void StopBonus()
        {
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
