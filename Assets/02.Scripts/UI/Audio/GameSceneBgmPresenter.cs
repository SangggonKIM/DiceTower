using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 게임 음악으로 시작하고, 엔딩이 열리면 클리어 음악으로, KEEP ROLLING으로 닫히면 게임 음악 루프로 되돌린다.
    public sealed class GameSceneBgmPresenter : ViewBase
    {
        [SerializeField] private BgmData _mainBgm;
        [SerializeField] private BgmData _endingBgm;

        private IBgmPlayer _bgmPlayer;
        private IEndingScreen _endingScreen;

        public void Construct(IBgmPlayer bgmPlayer, IEndingScreen endingScreen)
        {
            _bgmPlayer = bgmPlayer;
            _endingScreen = endingScreen;
            _bgmPlayer.PlayBgm(_mainBgm);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _endingScreen.OnEndingOpened += PlayEndingBgm;
            _endingScreen.OnClosed += ResumeMainBgm;
        }

        protected override void Unsubscribe()
        {
            _endingScreen.OnEndingOpened -= PlayEndingBgm;
            _endingScreen.OnClosed -= ResumeMainBgm;
        }

        private void PlayEndingBgm()
        {
            _bgmPlayer.PlayBgm(_endingBgm);
        }

        private void ResumeMainBgm()
        {
            _bgmPlayer.PlayBgmLoop(_mainBgm);
        }
    }
}
