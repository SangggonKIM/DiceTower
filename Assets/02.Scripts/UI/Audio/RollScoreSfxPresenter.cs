using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 점수가 붙을 때마다 음이 한 칸씩 올라간다. 점 → 내역 줄 → 최종값까지 같은 사다리를 이어 오르고, 다음 굴림에서 처음 음으로 돌아간다.
    public sealed class RollScoreSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _pipSfx;
        [SerializeField] private SfxData _comboLineSfx;
        [SerializeField] private SfxData _scoreJumpSfx;
        [SerializeField] private SfxData _coinSfx;
        [SerializeField] private PitchLadderData _scoreLadder;
        [SerializeField] private PitchLadderData _coinLadder;
        [Tooltip("점은 최대 30개가 0.45초에 몰려 오므로, 이 수만큼만 소리를 내야 음이 하나씩 들린다.")]
        [SerializeField, Min(1)] private int _maxPipNotes = 8;
        [SerializeField, Min(1)] private int _maxCoinNotes = 5;

        private ISfxPlayer _sfxPlayer;
        private IRollScoreEvents _scoreEvents;
        private int _scoreStep;
        private int _coinStep;

        public void Construct(ISfxPlayer sfxPlayer, IRollScoreEvents scoreEvents)
        {
            _sfxPlayer = sfxPlayer;
            _scoreEvents = scoreEvents;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _scoreEvents.OnScoreStarted += RestartLadders;
            _scoreEvents.OnPipArrived += PlayPip;
            _scoreEvents.OnLineShown += PlayLine;
            _scoreEvents.OnFinalGoldShown += PlayScoreJump;
            _scoreEvents.OnCoinArrived += PlayCoin;
        }

        protected override void Unsubscribe()
        {
            _scoreEvents.OnScoreStarted -= RestartLadders;
            _scoreEvents.OnPipArrived -= PlayPip;
            _scoreEvents.OnLineShown -= PlayLine;
            _scoreEvents.OnFinalGoldShown -= PlayScoreJump;
            _scoreEvents.OnCoinArrived -= PlayCoin;
        }

        private static bool IsNoteDue(int arrivedCount, int totalCount, int maxNotes)
        {
            int noteCount = Mathf.Min(maxNotes, totalCount);
            return arrivedCount * noteCount / totalCount > (arrivedCount - 1) * noteCount / totalCount;
        }

        private void RestartLadders()
        {
            _scoreStep = 0;
            _coinStep = 0;
        }

        private void PlayPip(int arrivedCount, int totalCount)
        {
            if (IsNoteDue(arrivedCount, totalCount, _maxPipNotes))
            {
                PlayNextScoreNote(_pipSfx);
            }
        }

        private void PlayLine(BreakdownLine line)
        {
            PlayNextScoreNote(line.Tier != null ? _comboLineSfx : _pipSfx);
        }

        private void PlayScoreJump()
        {
            PlayNextScoreNote(_scoreJumpSfx);
        }

        private void PlayCoin(int arrivedCount, int totalCount)
        {
            if (IsNoteDue(arrivedCount, totalCount, _maxCoinNotes))
            {
                _sfxPlayer.PlaySfx(_coinSfx, _coinLadder.ShapeAtStep(_coinStep++));
            }
        }

        private void PlayNextScoreNote(SfxData sfx)
        {
            _sfxPlayer.PlaySfx(sfx, _scoreLadder.ShapeAtStep(_scoreStep++));
        }
    }
}
