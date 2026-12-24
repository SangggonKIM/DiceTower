using System;
using UnityEngine;

namespace Game.UI
{
    // 버튼이 마우스와 누름에 얼마나 크게 반응하는지.
    [Serializable]
    public sealed class ButtonPoseFeel
    {
        [Header("마우스 올림")]
        [SerializeField] private float _raisedScale = 0.045f;
        [SerializeField, Min(0.01f)] private float _raiseSeconds = 0.22f;
        [SerializeField, Min(0.01f)] private float _wobbleSeconds = 0.45f;
        [SerializeField] private float _wobbleScale = 0.045f;
        [SerializeField] private float _wobbleDegrees = 2.4f;
        [SerializeField] private float _wobbleSwings = 2.5f;
        [Tooltip("마우스가 있는 쪽으로 기우는 각도.")]
        [SerializeField] private float _leanDegrees = 1.1f;
        [SerializeField] private float _leanSharpness = 14f;
        [SerializeField] private float _swayDegrees = 0.45f;
        [SerializeField] private float _swayHeight = 2f;
        [SerializeField, Min(0.01f)] private float _swaySeconds = 1.7f;

        [Header("누름")]
        [SerializeField, Min(0.01f)] private float _pressSeconds = 0.06f;
        [SerializeField, Min(0.01f)] private float _releaseSeconds = 0.55f;
        [SerializeField] private float _pressWiden = 0.03f;
        [SerializeField] private float _pressFlatten = 0.1f;

        [Header("살 수 없을 때 좌우로 흔들림(기준 해상도 px)")]
        [SerializeField] private float _refusePixels = 9f;
        [SerializeField, Min(0.01f)] private float _refuseSeconds = 0.35f;
        [SerializeField] private float _refuseSwings = 3f;

        public float RaisedScale
        {
            get { return _raisedScale; }
        }

        public float RaiseSeconds
        {
            get { return _raiseSeconds; }
        }

        public float WobbleSeconds
        {
            get { return _wobbleSeconds; }
        }

        public float WobbleScale
        {
            get { return _wobbleScale; }
        }

        public float WobbleDegrees
        {
            get { return _wobbleDegrees; }
        }

        public float WobbleSwings
        {
            get { return _wobbleSwings; }
        }

        public float LeanDegrees
        {
            get { return _leanDegrees; }
        }

        public float LeanSharpness
        {
            get { return _leanSharpness; }
        }

        public float SwayDegrees
        {
            get { return _swayDegrees; }
        }

        public float SwayHeight
        {
            get { return _swayHeight; }
        }

        public float SwaySeconds
        {
            get { return _swaySeconds; }
        }

        public float PressSeconds
        {
            get { return _pressSeconds; }
        }

        public float ReleaseSeconds
        {
            get { return _releaseSeconds; }
        }

        public float PressWiden
        {
            get { return _pressWiden; }
        }

        public float PressFlatten
        {
            get { return _pressFlatten; }
        }

        public float RefusePixels
        {
            get { return _refusePixels; }
        }

        public float RefuseSeconds
        {
            get { return _refuseSeconds; }
        }

        public float RefuseSwings
        {
            get { return _refuseSwings; }
        }

        public static ButtonPoseFeel Lerp(ButtonPoseFeel from, ButtonPoseFeel to, float ratio)
        {
            return new ButtonPoseFeel
            {
                _raisedScale = Mathf.Lerp(from._raisedScale, to._raisedScale, ratio),
                _raiseSeconds = Mathf.Lerp(from._raiseSeconds, to._raiseSeconds, ratio),
                _wobbleSeconds = Mathf.Lerp(from._wobbleSeconds, to._wobbleSeconds, ratio),
                _wobbleScale = Mathf.Lerp(from._wobbleScale, to._wobbleScale, ratio),
                _wobbleDegrees = Mathf.Lerp(from._wobbleDegrees, to._wobbleDegrees, ratio),
                _wobbleSwings = Mathf.Lerp(from._wobbleSwings, to._wobbleSwings, ratio),
                _leanDegrees = Mathf.Lerp(from._leanDegrees, to._leanDegrees, ratio),
                _leanSharpness = Mathf.Lerp(from._leanSharpness, to._leanSharpness, ratio),
                _swayDegrees = Mathf.Lerp(from._swayDegrees, to._swayDegrees, ratio),
                _swayHeight = Mathf.Lerp(from._swayHeight, to._swayHeight, ratio),
                _swaySeconds = Mathf.Lerp(from._swaySeconds, to._swaySeconds, ratio),
                _pressSeconds = Mathf.Lerp(from._pressSeconds, to._pressSeconds, ratio),
                _releaseSeconds = Mathf.Lerp(from._releaseSeconds, to._releaseSeconds, ratio),
                _pressWiden = Mathf.Lerp(from._pressWiden, to._pressWiden, ratio),
                _pressFlatten = Mathf.Lerp(from._pressFlatten, to._pressFlatten, ratio),
                _refusePixels = Mathf.Lerp(from._refusePixels, to._refusePixels, ratio),
                _refuseSeconds = Mathf.Lerp(from._refuseSeconds, to._refuseSeconds, ratio),
                _refuseSwings = Mathf.Lerp(from._refuseSwings, to._refuseSwings, ratio),
            };
        }
    }
}
