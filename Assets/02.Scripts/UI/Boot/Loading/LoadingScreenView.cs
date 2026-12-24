using UnityEngine;

namespace Game.UI
{
    public sealed class LoadingScreenView : MonoBehaviour
    {
        [SerializeField] private CrtScreenView _crtScreen;
        [SerializeField] private LoadingShowView _showView;
        [Tooltip("화면이 켜지기 시작해서 다 꺼질 때까지. 게임 씬을 읽는 데 더 오래 걸리면 그만큼 길어진다.")]
        [SerializeField, Min(1f)] private float _totalSeconds = 3f;

        public float TotalSeconds
        {
            get { return _totalSeconds; }
        }

        public float TurnOffSeconds
        {
            get { return _crtScreen.TurnOffSeconds; }
        }

        public void TurnOn()
        {
            _showView.PlayRandomShow();
            _crtScreen.TurnOn();
        }

        public void TurnOff()
        {
            _crtScreen.TurnOff();
        }
    }
}
