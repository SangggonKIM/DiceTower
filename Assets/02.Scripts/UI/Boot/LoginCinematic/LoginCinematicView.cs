using System;
using DG.Tweening;
using Game.Common;
using Game.Network;
using UnityEngine;

namespace Game.UI
{
    public sealed class LoginCinematicView : MonoBehaviour, ILoginCinematic
    {
        private enum Phase
        {
            Form,
            Shaking,
            FailureShown,
            Finished,
        }

        [SerializeField] private GameTitleView _title;
        [SerializeField] private LoginFormDiceView _formDice;
        [SerializeField] private DiceCupView _diceCup;
        [SerializeField] private DiceResultView _diceResult;
        [SerializeField] private IrisWipeView _irisWipe;
        [SerializeField] private SfxData _smokeSfx;
        [SerializeField] private SfxData _shakeSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;
        [SerializeField] private float _beforeLidSeconds = 0.25f;
        [SerializeField] private float _beforeShakeSeconds = 0.15f;
        [SerializeField] private float _afterShakeSeconds = 0.2f;
        [SerializeField] private float _showSevensSeconds = 0.5f;
        [SerializeField] private float _showErrorSeconds = 0.8f;
        [SerializeField] private int _shakesBeforeConnected = 2;

        private Phase _phase;
        private Sequence _sequence;
        private int _shakeCount;
        private int _requiredShakes;
        private Action _pendingReveal;
        private ISfxPlayer _sfxPlayer;
        private ISfxLoopPlayer _sfxLoopPlayer;

        public event Action OnFinished;

        public event Action OnErrorNumberShown;

        public void Construct(ISfxPlayer sfxPlayer, ISfxLoopPlayer sfxLoopPlayer)
        {
            _sfxPlayer = sfxPlayer;
            _sfxLoopPlayer = sfxLoopPlayer;
            _diceCup.Construct(sfxPlayer);
            _diceResult.Construct(sfxPlayer);
            _irisWipe.Construct(sfxPlayer);
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
            _sfxLoopPlayer?.StopSfxLoop();
        }

        public void BeginShaking()
        {
            if (_phase != Phase.Form && _phase != Phase.FailureShown)
            {
                return;
            }

            _sequence = DOTween.Sequence();
            if (_phase == Phase.Form)
            {
                _sequence
                    .Append(CreateSmokeSequence(_formDice.CreateTransformSequence(), _title.CreateVanishSequence()))
                    .AppendInterval(_beforeLidSeconds);
            }

            _phase = Phase.Shaking;
            _pendingReveal = null;
            _shakeCount = 0;
            _requiredShakes = 1;
            _sequence
                .Append(_diceCup.CreateCloseSequence())
                .AppendInterval(_beforeShakeSeconds)
                .OnComplete(ShakeUntilRevealed);
        }

        public void RevealConnected()
        {
            _requiredShakes = _shakesBeforeConnected;
            _pendingReveal = PlayConnected;
        }

        public void RevealFailure(ApiErrorCode errorCode, Action onRevealed)
        {
            _pendingReveal = () => PlayFailure(errorCode, onRevealed);
        }

        public void ReturnToForm(Action onReturned)
        {
            _sequence = DOTween.Sequence()
                .Append(CreateSmokeSequence(_formDice.CreateRestoreSequence(), _title.CreateAppearSequence()))
                .OnComplete(() =>
                {
                    _phase = Phase.Form;
                    onReturned();
                });
        }

        // 연기 소리의 타격에 맞춰 입력칸과 제목이 한꺼번에 사라지거나 나타난다.
        private Sequence CreateSmokeSequence(Sequence formSequence, Sequence titleSequence)
        {
            float hitTime = SfxData.HitSecondsOf(_smokeSfx);
            return DOTween.Sequence()
                .InsertSfx(hitTime, _sfxPlayer, _smokeSfx)
                .Insert(hitTime, formSequence)
                .Insert(hitTime, titleSequence);
        }

        private void ShakeUntilRevealed()
        {
            if (_pendingReveal != null && _shakeCount >= _requiredShakes)
            {
                _sfxLoopPlayer.StopSfxLoop();
                _pendingReveal();
                return;
            }

            _sfxLoopPlayer.PlaySfxLoop(_shakeSfx);
            _shakeCount++;
            _sequence = DOTween.Sequence().Append(_diceCup.CreateShakeTween()).OnComplete(ShakeUntilRevealed);
        }

        private void PlayConnected()
        {
            float firstSevenTime = _diceCup.LidOpenSoundSeconds + _syncTimings.LuckySeven.FirstStopSecondsAfterLidSound;
            _sequence = DOTween.Sequence()
                .AppendInterval(_afterShakeSeconds)
                .Append(_diceCup.CreateOpenSequence())
                .Insert(_afterShakeSeconds, _diceResult.CreateLuckySevenSequence(firstSevenTime))
                .AppendInterval(_showSevensSeconds)
                .Append(_irisWipe.CreateCloseSequence())
                .OnComplete(Finish);
        }

        private void PlayFailure(ApiErrorCode errorCode, Action onRevealed)
        {
            _diceResult.RollNumber(ApiErrorNumbers.NumberOf(errorCode));
            _sequence = DOTween.Sequence()
                .AppendInterval(_afterShakeSeconds)
                .Append(_diceCup.CreateOpenSequence())
                .AppendCallback(() => OnErrorNumberShown?.Invoke())
                .Append(_diceResult.CreateFailureSequence())
                .AppendInterval(_showErrorSeconds)
                .OnComplete(() =>
                {
                    _phase = Phase.FailureShown;
                    onRevealed();
                });
        }

        private void Finish()
        {
            _phase = Phase.Finished;
            OnFinished?.Invoke();
        }
    }
}
