using Game.Common;
using UnityEngine;

namespace Game.UI
{
    public sealed class LoginSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _errorSfx;

        private ISfxPlayer _sfxPlayer;
        private LoginCinematicView _cinematic;

        public void Construct(ISfxPlayer sfxPlayer, LoginCinematicView cinematic)
        {
            _sfxPlayer = sfxPlayer;
            _cinematic = cinematic;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _cinematic.OnErrorNumberShown += PlayError;
        }

        protected override void Unsubscribe()
        {
            _cinematic.OnErrorNumberShown -= PlayError;
        }

        private void PlayError()
        {
            _sfxPlayer.PlaySfx(_errorSfx);
        }
    }
}
