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
        [SerializeField] private LoadingShowSfxData _sfx;

        public LoadingShowSfxData Sfx
        {
            get { return _sfx; }
        }

        public Sprite FrameAt(int playedFrameCount)
        {
            return _frames[FrameIndexAt(playedFrameCount)];
        }

        public int FrameIndexAt(int playedFrameCount)
        {
            if (!IsRepeatAt(playedFrameCount))
            {
                return playedFrameCount;
            }

            int loopLength = _frames.Length - _loopStartFrame;
            return _loopStartFrame + ((playedFrameCount - _frames.Length) % loopLength);
        }

        public bool IsRepeatAt(int playedFrameCount)
        {
            return playedFrameCount >= _frames.Length;
        }
    }
}
