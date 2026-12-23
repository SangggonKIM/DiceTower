using Game.Common;
using UnityEngine;

namespace Game.UI
{
    public sealed class EndingSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _jackpotSfx;

        private ISfxPlayer _sfxPlayer;
        private IEndingScreen _endingScreen;

        public void Construct(ISfxPlayer sfxPlayer, IEndingScreen endingScreen)
        {
            _sfxPlayer = sfxPlayer;
            _endingScreen = endingScreen;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _endingScreen.OnEndingOpened += PlayJackpot;
        }

        protected override void Unsubscribe()
        {
            _endingScreen.OnEndingOpened -= PlayJackpot;
        }

        private void PlayJackpot()
        {
            _sfxPlayer.PlaySfx(_jackpotSfx);
        }
    }
}
