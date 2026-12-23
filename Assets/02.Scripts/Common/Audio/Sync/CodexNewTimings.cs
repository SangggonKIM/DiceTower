using System;
using UnityEngine;

namespace Game.Common
{
    // 다른 공개 소리와 함께 나오지 않을 때의 볼륨은 sfx_codex_new의 SfxData에 있다.
    [Serializable]
    public sealed class CodexNewTimings
    {
        [Tooltip("함께 나는 공개 소리의 타격보다 이만큼 늦게 NEW를 찍는다.")]
        [SerializeField, Min(0f)] private float _secondsAfterRevealHit = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _volumeWithReveal = 0.6f;

        public float SecondsAfterRevealHit
        {
            get { return _secondsAfterRevealHit; }
        }

        public SfxShape ShapeWithRevealOf(SfxData codexNewSfx)
        {
            return SfxData.ShapeAtVolume(codexNewSfx, _volumeWithReveal, 1f);
        }
    }
}
