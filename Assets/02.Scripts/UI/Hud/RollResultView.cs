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
        private const float StepPeakRatio = 1.15f;
        private const float StepPulseSeconds = 0.12f;
        private const float WeakFinalPeakRatio = 1.2f;
        private const float StrongFinalPeakRatio = 1.5f;
        private const float FinalPulseSeconds = 0.3f;
        private const float HotGoldScale = 1.15f;
        private const string StepMultiplierFormat = "{0} <size=55%>x{1}</size>";
        private const float ShakeSecondsPerStrength = 0.15f;
        private const float ShakePixelsPerStrength = 10f;
        private const float FlashAlpha = 0.6f;
        private const float FlashFadeSeconds = 0.35f;

        [SerializeField] private TMP_Text _rollGoldText;
        [SerializeField] private TMP_Text _breakdownText;
        [SerializeField] private RectTransform _shakeRoot;
        [SerializeField] private Image _flashImage;
        [Tooltip("점수가 목표에 가까울수록 숫자가 원래 색에서 이 색으로 달아오른다.")]
        [SerializeField] private Color _hotGoldColor = new Color(1f, 0.17f, 0.84f);

        private readonly StringBuilder _breakdownBuilder = new StringBuilder();
        private Vector2 _shakeRootRestPosition;
        private Color _calmGoldColor;
        private Tween _goldPulse;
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
            RenderGold(0);
            _goldPulse?.Kill();
            _rollGoldText.rectTransform.localScale = Vector3.one;
            _rollGoldText.color = _calmGoldColor;
        }

        // 배율이 붙기 전에는 점수 합만, 붙은 뒤에는 "합 x배율"을 보인다. 둘을 곱한 값은 ShowFinalGold에서 터뜨린다.
        public void ShowStep(double scoreSum, double multiplier, float intensity)
        {
            string sumLabel = NumberFormatter.Format(scoreSum);
            _rollGoldText.text = multiplier > 1
                ? string.Format(StepMultiplierFormat, sumLabel, NumberFormatter.FormatMultiplier(multiplier))
                : GoldPrefix + sumLabel;
            PulseGold(intensity, StepPeakRatio, StepPulseSeconds);
        }

        public void AppendLine(string line, Color color)
        {
            _breakdownBuilder.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(color)).Append('>')
                .Append(line).Append("</color>\n");
            _breakdownText.text = _breakdownBuilder.ToString();
        }

        public void ShowFinalGold(double gold, float intensity)
        {
            RenderGold(gold);
            PulseGold(intensity, Mathf.Lerp(WeakFinalPeakRatio, StrongFinalPeakRatio, intensity), FinalPulseSeconds);
        }

        public void Shake(float strength)
        {
            if (strength <= 0f)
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
            _calmGoldColor = _rollGoldText.color;
        }

        private void RenderGold(double gold)
        {
            _rollGoldText.text = GoldPrefix + NumberFormatter.Format(gold);
        }

        private void PulseGold(float intensity, float peakRatio, float seconds)
        {
            _rollGoldText.color = Color.Lerp(_calmGoldColor, _hotGoldColor, intensity);
            _goldPulse?.Kill();
            _goldPulse = ScalePulse.Play(_rollGoldText.rectTransform, Mathf.Lerp(1f, HotGoldScale, intensity), peakRatio, seconds);
        }

        private void OnDestroy()
        {
            _goldPulse?.Kill();
            _shakeTween?.Kill();
            _flashTween?.Kill();
        }
    }
}
