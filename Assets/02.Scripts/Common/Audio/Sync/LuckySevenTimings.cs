using System;
using UnityEngine;

namespace Game.Common
{
    [Serializable]
    public sealed class LuckySevenTimings
    {
        [Tooltip("7이 하나씩 멈추는 시각(첫 번째 7 기준).")]
        [SerializeField]
        private SfxCue[] _stops =
        {
            new SfxCue(0f, 0.6f, 1.122f),
            new SfxCue(0.2f, 0.65f, 1.414f),
            new SfxCue(0.55f, 0.75f, 1.682f),
        };

        [Tooltip("마지막 7과 함께 겹치는 화음(sfx_codex_new)의 볼륨.")]
        [SerializeField, Range(0f, 1f)] private float _chordVolume = 1f;
        [Tooltip("sfx_login_lid_open의 큰 부분이 끝나는 시점(클립 시작 기준).")]
        [SerializeField, Min(0f)] private float _lidOpenMainSeconds = 0.27f;
        [Tooltip("열림 소리의 큰 부분이 끝난 뒤 첫 번째 7까지 비우는 시간.")]
        [SerializeField, Min(0f)] private float _gapAfterLidSeconds = 0.2f;

        public int LastStopIndex
        {
            get { return _stops.Length - 1; }
        }

        public float FirstStopSecondsAfterLidSound
        {
            get { return _lidOpenMainSeconds + _gapAfterLidSeconds; }
        }

        public SfxCue StopAt(int sevenIndex)
        {
            return _stops[Mathf.Min(sevenIndex, LastStopIndex)];
        }

        public SfxShape ChordShapeOf(SfxData chordSfx)
        {
            return SfxData.ShapeAtVolume(chordSfx, _chordVolume, 1f);
        }
    }
}
