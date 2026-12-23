using System;
using UnityEngine;

namespace Game.Common
{
    // 이어지는 소리 가운데 하나: 언제, 어떤 볼륨과 재생 속도로 낼지.
    [Serializable]
    public sealed class SfxCue
    {
        [SerializeField, Min(0f)] private float _seconds;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [Tooltip("재생 속도. 1.122 = 2반음 위, 2 = 한 옥타브 위.")]
        [SerializeField, Range(0.1f, 3f)] private float _pitch = 1f;

        public SfxCue(float seconds, float volume, float pitch)
        {
            _seconds = seconds;
            _volume = volume;
            _pitch = pitch;
        }

        public float Seconds
        {
            get { return _seconds; }
        }

        public SfxShape ShapeOf(SfxData sfx)
        {
            return SfxData.ShapeAtVolume(sfx, _volume, _pitch);
        }
    }
}
