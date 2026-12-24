using Game.Common;
using UnityEngine;

namespace Game.UI
{
    public sealed class LoadingScreenView : MonoBehaviour
    {
        [SerializeField] private CrtScreenView _crtScreen;
        [SerializeField] private LoadingShowView _showView;
        [SerializeField] private LoadingSfxPresenter _sfxPresenter;
        [Tooltip("브라운관 안에 비치는 글자, 빛살, 볼거리의 부모.")]
        [SerializeField] private GameObject _content;
        [Tooltip("화면이 켜지기 시작해서 다 꺼질 때까지. 게임 씬을 읽느라 멈추거나 더 오래 걸리면 그만큼 길어진다.")]
        [SerializeField, Min(1f)] private float _totalSeconds = 3.5f;

        public float TotalSeconds
        {
            get { return _totalSeconds; }
        }

        public float TurnOnSeconds
        {
            get { return _crtScreen.TurnOnSeconds; }
        }

        public float TurnOffSeconds
        {
            get { return _crtScreen.TurnOffSeconds; }
        }

        public void Construct(ISfxPlayer sfxPlayer, ISfxLoopVoicePlayer sfxLoopPlayer)
        {
            _crtScreen.Construct(sfxPlayer);
            _sfxPresenter.Construct(sfxPlayer, sfxLoopPlayer);
        }

        public void TurnOn()
        {
            RestartContentMotion();
            _showView.ChooseRandomShow();
            _crtScreen.TurnOn();
        }

        public void StartShow()
        {
            _showView.StartShow();
        }

        public void TurnOff()
        {
            _sfxPresenter.enabled = false;
            _crtScreen.TurnOff();
        }

        // 글자 물결과 빛살은 검은 화면 뒤에서 이미 움직이고 있었다. 화면이 켜지는 순간에 둘을 함께 처음부터 시작한다.
        private void RestartContentMotion()
        {
            _content.SetActive(false);
            _content.SetActive(true);
        }
    }
}
