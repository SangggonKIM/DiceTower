using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 다음 자동 굴림까지 남은 시간이 적힌 칩. 1초가 지날 때마다 튀고, 켜고 끌 때 뒤집힌다.
    public sealed class AutoRollChipView : MonoBehaviour
    {
        private const float RestScale = 1f;
        private const float TenthsPerSecond = 10f;
        private const float WholeSecondsFrom = 10f;
        private const string TenthsPattern = "{0:1}";
        private const string WholePattern = "{0:0}";
        // 숫자와 달리 칩 테두리에 닿아서 자간을 좁힌다.
        private const string DisabledLabel = "<cspace=-2>OFF</cspace>";
        private const int NothingShown = -1;

        [SerializeField] private Image _chip;
        [SerializeField] private TMP_Text _secondsText;
        [SerializeField] private Sprite _enabledSprite;
        [SerializeField] private Sprite _disabledSprite;
        [SerializeField] private Color _countingColor = Color.yellow;
        [Tooltip("굴리는 중이라 시간이 멈춰 있을 때.")]
        [SerializeField] private Color _waitingColor = Color.gray;
        [SerializeField] private Color _disabledColor = Color.gray;
        [SerializeField, Min(1f)] private float _secondPeakScale = 1.12f;
        [SerializeField, Min(0.01f)] private float _secondPopSeconds = 0.3f;
        [Tooltip("마지막 1초에 튀는 크기.")]
        [SerializeField, Min(1f)] private float _lastSecondPeakScale = 1.24f;
        [SerializeField, Min(0.01f)] private float _flipSeconds = 0.14f;

        private int _shownTenths = NothingShown;
        private int _shownWholeSeconds = NothingShown;
        private bool _isEnabled;
        private bool _isLocked;
        private Sequence _moving;

        // 잠겨 있으면 자물쇠가 가리는 자리라 글자를 비워 둔다.
        public void ShowEnabled(bool isEnabled, bool isLocked, bool isAnimated)
        {
            bool isFlipped = isAnimated && _isEnabled != isEnabled;
            _isEnabled = isEnabled;
            _isLocked = isLocked;
            _shownTenths = NothingShown;
            _shownWholeSeconds = NothingShown;
            RestartMove();
            if (!isFlipped)
            {
                ShowFace();
                return;
            }

            float halfSeconds = _flipSeconds / 2f;
            _moving.Append(transform.DOScaleX(0f, halfSeconds).SetEase(Ease.InQuad))
                .AppendCallback(ShowFace)
                .Append(transform.DOScaleX(RestScale, halfSeconds).SetEase(Ease.OutBack));
        }

        public void ShowSeconds(float seconds, bool isCountingDown)
        {
            _secondsText.color = isCountingDown ? _countingColor : _waitingColor;
            int tenths = Mathf.CeilToInt(seconds * TenthsPerSecond);
            if (_shownTenths == tenths)
            {
                return;
            }

            _shownTenths = tenths;
            _secondsText.SetText(seconds >= WholeSecondsFrom ? WholePattern : TenthsPattern, tenths / TenthsPerSecond);
            PopOnNewSecond(Mathf.CeilToInt(seconds), isCountingDown);
        }

        private void OnDisable()
        {
            RestartMove();
            _moving.Kill();
            ShowFace();
        }

        private void PopOnNewSecond(int wholeSeconds, bool isCountingDown)
        {
            bool hasSecondPassed = isCountingDown && wholeSeconds < _shownWholeSeconds;
            _shownWholeSeconds = wholeSeconds;
            if (!hasSecondPassed)
            {
                return;
            }

            float peakScale = wholeSeconds <= 1 ? _lastSecondPeakScale : _secondPeakScale;
            RestartMove().Append(ScalePulse.PlayBounce(transform, RestScale, peakScale, _secondPopSeconds));
        }

        private void ShowFace()
        {
            _chip.sprite = _isEnabled ? _enabledSprite : _disabledSprite;
            if (!_isEnabled)
            {
                _secondsText.text = _isLocked ? string.Empty : DisabledLabel;
                _secondsText.color = _disabledColor;
            }
        }

        private Sequence RestartMove()
        {
            _moving?.Kill();
            transform.localScale = Vector3.one * RestScale;
            _moving = DOTween.Sequence().SetUpdate(true);
            return _moving;
        }
    }
}
