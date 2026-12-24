using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 연출 글자 하나의 등장: 확 커졌다 출렁이며 기울고 글자마다 시차를 두고 튄다. 머무는 동안에는 물결이 되풀이된다.
    public sealed class TextPopMotion : MonoBehaviour
    {
        private const int TiltVibrato = 8;
        private const float TiltElasticity = 0.8f;

        [SerializeField] private RectTransform _root;
        [SerializeField] private JigglingText _characters;
        [Tooltip("1이면 크기를 건드리지 않는다. 크기를 다른 연출이 정하는 글자에 쓴다.")]
        [SerializeField, Min(1f)] private float _peakScale = 1.5f;
        [SerializeField, Min(0.05f)] private float _seconds = 0.55f;
        [SerializeField, Range(0f, 45f)] private float _tiltDegrees = 7f;
        [SerializeField, Range(0f, 1f)] private float _jiggleStrength = 1f;
        [Tooltip("0이면 물결을 되풀이하지 않는다.")]
        [SerializeField, Min(0f)] private float _waveGapSeconds = 1.4f;
        [SerializeField, Range(0f, 1f)] private float _waveStrength = 0.45f;
        [Tooltip("켜면 화면에 나타날 때마다 저절로 튄다.")]
        [SerializeField] private bool _playsOnEnable = true;

        private Tween _popTween;
        private Tween _tiltTween;
        private Tween _waveTween;

        public void Play()
        {
            KillTweens();
            _characters.Jiggle(_jiggleStrength);
            _root.localRotation = Quaternion.identity;
            _tiltTween = _root.DOPunchRotation(new Vector3(0f, 0f, _tiltDegrees), _seconds, TiltVibrato, TiltElasticity);
            if (_peakScale > 1f)
            {
                _root.localScale = Vector3.one;
                _popTween = ScalePulse.PlayBounce(_root, 1f, _peakScale, _seconds);
            }

            if (_waveGapSeconds > 0f)
            {
                _waveTween = DOTween.Sequence()
                    .AppendInterval(_waveGapSeconds)
                    .AppendCallback(() => _characters.Jiggle(_waveStrength))
                    .SetLoops(-1);
            }
        }

        private void OnEnable()
        {
            if (_playsOnEnable)
            {
                Play();
            }
        }

        private void OnDisable()
        {
            KillTweens();
        }

        private void KillTweens()
        {
            _popTween?.Kill();
            _tiltTween?.Kill();
            _waveTween?.Kill();
        }
    }
}
