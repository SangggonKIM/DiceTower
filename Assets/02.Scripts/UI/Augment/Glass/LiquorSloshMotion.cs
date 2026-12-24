using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 술의 출렁임. 가만히 있어도 조금 흔들리고, 건드리면 크게 기울었다가 천천히 가라앉는다.
    [Serializable]
    public sealed class LiquorSloshMotion
    {
        [SerializeField, Min(0f)] private float _restTilt = 0.02f;
        [SerializeField, Min(0f)] private float _restRipple = 0.7f;
        [SerializeField, Min(0f)] private float _kickTilt = 0.15f;
        [SerializeField, Min(0f)] private float _kickRipple = 1.6f;
        [SerializeField, Min(0.1f)] private float _kickSeconds = 2.2f;
        [SerializeField, Min(0f)] private float _tiltSpeed = 2.4f;
        [SerializeField, Min(0f)] private float _kickTiltSpeed = 8f;
        [SerializeField, Min(0f)] private float _rippleSpeed = 2.6f;

        private Tween _calming;
        private float _agitation;
        private float _tiltPhase;
        private float _ripplePhase;

        public void Kick(float strength)
        {
            _calming?.Kill();
            _calming = ValueTween.Create(Mathf.Max(_agitation, strength), 0f, _kickSeconds, agitation => _agitation = agitation)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        public void Advance(float deltaSeconds)
        {
            _tiltPhase += deltaSeconds * Mathf.Lerp(_tiltSpeed, _kickTiltSpeed, _agitation);
            _ripplePhase += deltaSeconds * Mathf.Lerp(_rippleSpeed, _rippleSpeed * 2f, _agitation);
        }

        public LiquorPose PoseAt(float level, GlassShape shape)
        {
            // 술이 얕을 때 크게 기울면 바닥이 드러나므로 깊이만큼만 흔든다.
            float depth = Mathf.Clamp01((level - shape.FloorY) / (shape.BrimY - shape.FloorY) * 3f);
            float tilt = Mathf.Sin(_tiltPhase) * (_restTilt + (_kickTilt * _agitation)) * depth;
            float ripple = (_restRipple + (_kickRipple * _agitation)) * depth;
            return new LiquorPose(level, tilt, ripple, _ripplePhase, shape.RippleWaves);
        }

        public void Stop()
        {
            _calming?.Kill();
            _agitation = 0f;
        }
    }
}
