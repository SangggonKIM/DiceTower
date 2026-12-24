using System.Collections.Generic;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 로딩 화면 볼거리 하나의 소리표. 볼거리는 미리 그려 둔 그림을 넘기는 것이라, 소리의 시점을 그림의 장 번호로 적는다.
    [CreateAssetMenu(fileName = "sfx_loading_show_new", menuName = "DiceTower/Audio/Loading Show SFX")]
    public sealed class LoadingShowSfxData : ScriptableObject
    {
        [SerializeField] private FrameSfxCue[] _cues;
        [SerializeField] private FrameLoopSfxCue[] _loops;
        [SerializeField] private LetterWaveSfxCue _letterWave;

        public IReadOnlyList<FrameSfxCue> Cues
        {
            get { return _cues; }
        }

        public IReadOnlyList<FrameLoopSfxCue> Loops
        {
            get { return _loops; }
        }

        public LetterWaveSfxCue LetterWave
        {
            get { return _letterWave; }
        }

        public void LoadClips()
        {
            foreach (FrameSfxCue cue in _cues)
            {
                LoadClipsOf(cue.Sfx);
            }

            foreach (FrameLoopSfxCue loop in _loops)
            {
                LoadClipsOf(loop.Sfx);
            }

            LoadClipsOf(_letterWave.Sfx);
        }

        private static void LoadClipsOf(SfxData sfx)
        {
            if (sfx != null)
            {
                sfx.LoadClips();
            }
        }
    }
}
