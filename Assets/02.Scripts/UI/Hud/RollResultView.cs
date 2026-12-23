using System.Text;
using DG.Tweening;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 3절 4번 "이번 굴림" 패널. 그리기만 하고, 순서와 타이밍은 RollScorePresenter가 정한다.
    public sealed class RollResultView : MonoBehaviour
    {
        private const string GoldPrefix = "+";
        private const float FinalPunchScale = 0.35f;
        private const float FinalPunchSeconds = 0.3f;
        private const float ShakeSecondsPerStrength = 0.15f;
        private const float ShakePixelsPerStrength = 10f;
        private const float FlashAlpha = 0.6f;
        private const float FlashFadeSeconds = 0.35f;

        [SerializeField] private TMP_Text _rollGoldText;
        [SerializeField] private TMP_Text _breakdownText;
        [SerializeField] private RectTransform _shakeRoot;
        [SerializeField] private Image _flashImage;

        private readonly StringBuilder _breakdownBuilder = new StringBuilder();
        private Vector2 _shakeRootRestPosition;
        private Tween _punchTween;
        private Tween _shakeTween;
        private Tween _flashTween;

        public Vector3 RollGoldPosition
        {
            get { return _rollGoldText.rectTransform.position; }
        }

        public void BeginRoll()
        {
            _breakdownBuilder.Clear();
            _breakdownText.text = string.Empty;
            ShowRunningGold(0);
        }

        public void ShowRunningGold(double gold)
        {
            _rollGoldText.text = GoldPrefix + NumberFormatter.Format(gold);
        }

        public void AppendLine(string line, Color color)
        {
            _breakdownBuilder.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(color)).Append('>')
                .Append(line).Append("</color>\n");
            _breakdownText.text = _breakdownBuilder.ToString();
        }

        public void ShowFinalGold(double gold)
        {
            ShowRunningGold(gold);
            _punchTween?.Complete();
            _punchTween = _rollGoldText.rectTransform.DOPunchScale(Vector3.one * FinalPunchScale, FinalPunchSeconds);
        }

        public void Shake(int strength)
        {
            if (strength <= 0)
            {
                return;
            }

            _shakeTween?.Complete();
            _shakeTween = _shakeRoot.DOShakeAnchorPos(ShakeSecondsPerStrength * strength, ShakePixelsPerStrength * strength)
                .OnComplete(() => _shakeRoot.anchoredPosition = _shakeRootRestPosition);
        }

        public void Flash()
        {
            _flashTween?.Kill();
            _flashImage.color = new Color(1f, 1f, 1f, FlashAlpha);
            _flashTween = _flashImage.DOFade(0f, FlashFadeSeconds);
        }

        private void Awake()
        {
            _shakeRootRestPosition = _shakeRoot.anchoredPosition;
        }

        private void OnDestroy()
        {
            _punchTween?.Kill();
            _shakeTween?.Kill();
            _flashTween?.Kill();
        }
    }
}
