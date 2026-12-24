using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Game.UI
{
    // 로딩 화면 구석에서 카지노 볼거리(칩, 룰렛, 슬롯머신, 도미노) 가운데 하나를 골라 보여 준다.
    public sealed class LoadingShowView : MonoBehaviour
    {
        private const int NothingShown = -1;

        [SerializeField] private Image _image;
        [SerializeField] private LoadingShow[] _shows;
        [SerializeField, Min(1f)] private float _framesPerSecond = 20f;

        private bool _isPlaying;
        private float _startTime;
        private int _shownFrame;

        // 그림이 넘어간 그 프레임에 알린다: (볼거리, 지난번 뒤로 처음 지나간 장, 지금 보이는 장).
        // 화면이 끊기면 여러 장을 한꺼번에 건너뛰므로 범위로 넘긴다. 장 번호는 되풀이해도 처음부터 이어서 센다.
        public event Action<LoadingShow, int, int> OnFramesPassed;

        // 화면이 켜지기 전에는 null이다.
        public LoadingShow ChosenShow { get; private set; }

        // 화면이 켜지는 동안에는 첫 장을 세워 둔다.
        public void ChooseRandomShow()
        {
            ChosenShow = _shows[Random.Range(0, _shows.Length)];
            _image.sprite = ChosenShow.FrameAt(0);
        }

        public void StartShow()
        {
            _isPlaying = true;
            _startTime = Time.unscaledTime;
            _shownFrame = NothingShown;
            ShowCurrentFrame();
        }

        private void Update()
        {
            if (_isPlaying)
            {
                ShowCurrentFrame();
            }
        }

        private void ShowCurrentFrame()
        {
            int playedFrame = (int)((Time.unscaledTime - _startTime) * _framesPerSecond);
            if (playedFrame == _shownFrame)
            {
                return;
            }

            int firstPassedFrame = _shownFrame + 1;
            _shownFrame = playedFrame;
            _image.sprite = ChosenShow.FrameAt(playedFrame);
            OnFramesPassed?.Invoke(ChosenShow, firstPassedFrame, playedFrame);
        }
    }
}
