using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 버튼이 지금 취할 자세(크기, 기울기, 위치). 마우스가 닿으면 커지며 갸우뚱 출렁이고, 누르면 납작해졌다가 튕겨 나온다.
    // 히트스톱이나 배속과 상관없이 손에 붙어야 하므로 실제 시간으로 움직인다.
    public sealed class ButtonPoseMotion
    {
        private const float SettledLean = 0.001f;

        private ButtonPoseFeel _feel;
        private float _lean;
        private float _wobble;
        private float _refusal;
        private Tween _raising;
        private Tween _pressing;
        private Tween _wobbling;
        private Tween _refusing;

        public ButtonPoseMotion(ButtonPoseFeel feel)
        {
            _feel = feel;
        }

        public bool IsRaised { get; private set; }

        public float Raise { get; private set; }

        public float Press { get; private set; }

        public bool IsResting
        {
            get
            {
                return !IsRaised && Mathf.Abs(_lean) < SettledLean
                    && !_raising.IsActive() && !_pressing.IsActive() && !_wobbling.IsActive() && !_refusing.IsActive();
            }
        }

        public Vector3 Scale
        {
            get
            {
                float scale = 1f + Raise * _feel.RaisedScale + _wobble * _feel.WobbleScale;
                return new Vector3(scale * (1f + Press * _feel.PressWiden), scale * (1f - Press * _feel.PressFlatten), 1f);
            }
        }

        public float Degrees
        {
            get { return _wobble * _feel.WobbleDegrees - _lean * _feel.LeanDegrees + Mathf.Sin(SwayAngle) * _feel.SwayDegrees * Raise; }
        }

        public Vector2 Offset
        {
            get { return new Vector2(_refusal * _feel.RefusePixels, Mathf.Cos(SwayAngle * 0.5f) * _feel.SwayHeight * Raise); }
        }

        private float SwayAngle
        {
            get { return Time.unscaledTime / _feel.SwaySeconds * Mathf.PI * 2f; }
        }

        public void ChangeFeel(ButtonPoseFeel feel)
        {
            _feel = feel;
        }

        public void SetRaised(bool isRaised)
        {
            if (isRaised == IsRaised)
            {
                return;
            }

            IsRaised = isRaised;
            _raising?.Kill();
            _raising = ValueTween.Create(Raise, isRaised ? 1f : 0f, _feel.RaiseSeconds, raise => Raise = raise)
                .SetEase(isRaised ? Ease.OutBack : Ease.OutQuad)
                .SetUpdate(true);
            if (isRaised)
            {
                Wobble();
            }
        }

        // pointerSide: 마우스가 왼쪽 끝이면 -1, 오른쪽 끝이면 1.
        public void LeanTowards(float pointerSide)
        {
            float targetLean = IsRaised ? pointerSide : 0f;
            _lean = Mathf.Lerp(_lean, targetLean, 1f - Mathf.Exp(-_feel.LeanSharpness * Time.unscaledDeltaTime));
        }

        public Tween PressDown()
        {
            return MovePress(1f, _feel.PressSeconds, Ease.OutQuad);
        }

        public void Release()
        {
            MovePress(0f, _feel.ReleaseSeconds, Ease.OutElastic);
        }

        // Enter로 누르면 눌렀다 떼는 과정이 없어서, 클릭된 순간 눌림부터 다시 보여 준다.
        public void PressAndRelease()
        {
            PressDown().OnComplete(Release);
        }

        public void Wobble()
        {
            _wobbling?.Kill();
            _wobbling = CreateSwing(_feel.WobbleSeconds, _feel.WobbleSwings, wobble => _wobble = wobble);
        }

        public void Refuse()
        {
            _refusing?.Kill();
            _refusing = CreateSwing(_feel.RefuseSeconds, _feel.RefuseSwings, refusal => _refusal = refusal);
        }

        public void Stop()
        {
            _raising?.Kill();
            _pressing?.Kill();
            _wobbling?.Kill();
            _refusing?.Kill();
            IsRaised = false;
            Raise = 0f;
            Press = 0f;
            _lean = 0f;
            _wobble = 0f;
            _refusal = 0f;
        }

        private Tween MovePress(float target, float seconds, Ease ease)
        {
            _pressing?.Kill();
            _pressing = ValueTween.Create(Press, target, seconds, press => Press = press).SetEase(ease).SetUpdate(true);
            return _pressing;
        }

        private static Tween CreateSwing(float seconds, float swings, Action<float> apply)
        {
            return ValueTween.Create(0f, 1f, seconds, progress => apply(Mathf.Sin(progress * swings * Mathf.PI * 2f) * (1f - progress) * (1f - progress)))
                .SetUpdate(true);
        }
    }
}
