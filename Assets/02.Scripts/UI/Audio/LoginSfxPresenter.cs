using Game.Common;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    public sealed class LoginSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _errorSfx;
        [SerializeField] private SfxData _typeSfx;
        [SerializeField] private SfxData _deleteSfx;
        [SerializeField] private TMP_InputField _emailInput;
        [SerializeField] private TMP_InputField _passwordInput;

        private ISfxPlayer _sfxPlayer;
        private LoginCinematicView _cinematic;
        private InputFieldTyping[] _typings;

        public void Construct(ISfxPlayer sfxPlayer, LoginCinematicView cinematic)
        {
            _sfxPlayer = sfxPlayer;
            _cinematic = cinematic;
            _typings = new[] { new InputFieldTyping(_emailInput), new InputFieldTyping(_passwordInput) };
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _cinematic.OnErrorNumberShown += PlayError;
            foreach (InputFieldTyping typing in _typings)
            {
                typing.OnTyped += PlayType;
                typing.OnDeleted += PlayDelete;
                typing.StartListening();
            }
        }

        protected override void Unsubscribe()
        {
            _cinematic.OnErrorNumberShown -= PlayError;
            foreach (InputFieldTyping typing in _typings)
            {
                typing.StopListening();
                typing.OnTyped -= PlayType;
                typing.OnDeleted -= PlayDelete;
            }
        }

        private void PlayError()
        {
            _sfxPlayer.PlaySfx(_errorSfx);
        }

        private void PlayType()
        {
            PlayInsteadOf(_deleteSfx, _typeSfx);
        }

        private void PlayDelete()
        {
            PlayInsteadOf(_typeSfx, _deleteSfx);
        }

        private void PlayInsteadOf(SfxData stoppedSfx, SfxData playedSfx)
        {
            _sfxPlayer.StopSfx(stoppedSfx);
            _sfxPlayer.PlaySfx(playedSfx);
        }
    }
}
