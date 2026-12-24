using System;
using UnityEngine;

namespace Game.UI
{
    [Serializable]
    public sealed class LoadingShow
    {
        [SerializeField] private Sprite[] _frames;
        [Tooltip("로딩이 길어져 마지막 장까지 다 나오면 이 장부터 되풀이한다.")]
        [SerializeField, Min(0)] private int _loopStartFrame;

        public Sprite FrameAt(int playedFrameCount)
        {
            if (playedFrameCount < _frames.Length)
            {
                return _frames[playedFrameCount];
            }

            int loopLength = _frames.Length - _loopStartFrame;
            return _frames[_loopStartFrame + ((playedFrameCount - _frames.Length) % loopLength)];
        }
    }
}
