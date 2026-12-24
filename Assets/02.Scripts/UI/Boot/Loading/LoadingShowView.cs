using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 로딩 화면 구석에서 카지노 볼거리(칩, 룰렛, 슬롯머신, 도미노) 가운데 하나를 골라 보여 준다.
    public sealed class LoadingShowView : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private LoadingShow[] _shows;
        [SerializeField, Min(1f)] private float _framesPerSecond = 20f;

        private LoadingShow _playingShow;
        private float _startTime;

        public void PlayRandomShow()
        {
            _playingShow = _shows[Random.Range(0, _shows.Length)];
            _startTime = Time.unscaledTime;
            ShowCurrentFrame();
        }

        private void Update()
        {
            if (_playingShow != null)
            {
                ShowCurrentFrame();
            }
        }

        private void ShowCurrentFrame()
        {
            _image.sprite = _playingShow.FrameAt((int)((Time.unscaledTime - _startTime) * _framesPerSecond));
        }
    }
}
