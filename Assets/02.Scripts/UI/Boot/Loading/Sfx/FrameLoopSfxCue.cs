using System;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    [Serializable]
    public sealed class FrameLoopSfxCue
    {
        [SerializeField] private SfxData _sfx;
        [Tooltip("이 장이 보일 때 시작한다(0부터).")]
        [SerializeField, Min(0)] private int _startFrame;
        [Tooltip("이 장이 보일 때 줄어들며 멈춘다.")]
        [SerializeField, Min(0)] private int _stopFrame;
        [SerializeField, Min(0f)] private float _stopFadeSeconds = 0.05f;
        [Tooltip("장 번호에 따른 피치. 그림이 도는 속도에 맞춘다.")]
        [SerializeField] private AnimationCurve _pitchByFrame = AnimationCurve.Constant(0f, 1f, 1f);
        [Tooltip("이 장부터 멈출 때까지 아래 볼륨으로 낮춘다. 낮추지 않으려면 멈추는 장보다 크게 둔다.")]
        [SerializeField, Min(0)] private int _quietFromFrame = int.MaxValue;
        [SerializeField, Range(0f, 1f)] private float _quietVolume = 0.1f;

        public SfxData Sfx
        {
            get { return _sfx; }
        }

        public float StopFadeSeconds
        {
            get { return _stopFadeSeconds; }
        }

        public bool IsSoundingAt(int frameIndex)
        {
            return frameIndex >= _startFrame && frameIndex < _stopFrame;
        }

        public SfxShape ShapeAt(int frameIndex)
        {
            float pitch = _pitchByFrame.Evaluate(frameIndex);
            return frameIndex < _quietFromFrame
                ? SfxShape.AtPitch(1f, pitch)
                : SfxData.ShapeAtVolume(_sfx, _quietVolume, pitch);
        }
    }
}
