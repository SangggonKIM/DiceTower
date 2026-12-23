using System;
using DG.Tweening;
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

        public event Action OnFinished;

        private void OnDestroy()
        {
            _sequence?.Kill();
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
                    .Append(_formDice.CreateTransformSequence())
                    .Join(_title.CreateVanishSequence())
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
                .Append(_formDice.CreateRestoreSequence())
                .Join(_title.CreateAppearSequence())
                .OnComplete(() =>
                {
                    _phase = Phase.Form;
                    onReturned();
                });
        }

        private void ShakeUntilRevealed()
        {
            if (_pendingReveal != null && _shakeCount >= _requiredShakes)
            {
                _pendingReveal();
                return;
            }

            _shakeCount++;
            _sequence = DOTween.Sequence().Append(_diceCup.CreateShakeTween()).OnComplete(ShakeUntilRevealed);
        }

        private void PlayConnected()
        {
            _diceResult.RollLuckySevens();
            _sequence = DOTween.Sequence()
                .AppendInterval(_afterShakeSeconds)
                .Append(_diceCup.CreateOpenSequence())
                .Append(_diceResult.CreateCelebrateSequence())
                .AppendInterval(_showSevensSeconds)
                .Append(_irisWipe.CreateCloseTween())
                .OnComplete(Finish);
        }

        private void PlayFailure(ApiErrorCode errorCode, Action onRevealed)
        {
            _diceResult.RollNumber(ApiErrorNumbers.NumberOf(errorCode));
            _sequence = DOTween.Sequence()
                .AppendInterval(_afterShakeSeconds)
                .Append(_diceCup.CreateOpenSequence())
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
