using DG.Tweening;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 3절 4번 "이번 굴림" 전광판의 숫자. 그리기만 하고, 순서와 타이밍은 RollScorePresenter가 정한다.
    public sealed class RollResultView : MonoBehaviour
    {
        private const string GoldPrefix = "+";
        private const float DicePeakRatio = 1.12f;
        private const float DicePulseSeconds = 0.12f;
        private const float WeakBonusPeakRatio = 1.28f;
        private const float StrongBonusPeakRatio = 1.8f;
        private const float BonusBounceSeconds = 0.5f;
        private const float WeakTiltDegrees = 4f;
        private const float StrongTiltDegrees = 15f;
        private const float TiltSeconds = 0.35f;
        private const int TiltVibrato = 8;
        private const float TiltElasticity = 0.8f;
        private const float WeakFinalPeakRatio = 1.45f;
        private const float StrongFinalPeakRatio = 1.9f;
        private const float FinalBounceSeconds = 0.6f;
        private const float HotGoldScale = 1.15f;
        private const float DrainedGoldScale = 0.55f;
        private const float DrainWideRatio = 1.25f;
        private const float DrainFlatRatio = 0.75f;
        private const float VanishSeconds = 0.14f;
        private const float ShakeSecondsPerStrength = 0.15f;
        private const float ShakePixelsPerStrength = 10f;
        private const float FlashAlpha = 0.6f;
        private const float FlashFadeSeconds = 0.35f;

        [SerializeField] private TMP_Text _rollGoldText;
        [SerializeField] private JigglingText _rollGoldJiggle;
        [Tooltip("불덩어리 위에서 읽히도록 글로우를 어두운 불색으로 바꾼 글자 재질.")]
        [SerializeField] private Material _burningGoldMaterial;
        [SerializeField] private RectTransform _shakeRoot;
        [SerializeField] private MarqueeSignView _sign;
        [Tooltip("주사위가 하나씩 쌓일 때 간판이 튀는 세기. 보너스와 최종 점수보다 약해야 한다.")]
        [SerializeField, Range(0f, 1f)] private float _diceScorePop = 0.35f;
        [Tooltip("최종 점수가 작아도 간판은 적어도 이만큼 튄다.")]
        [SerializeField, Range(0f, 1f)] private float _weakestFinalPop = 0.5f;
        [SerializeField] private Image _flashImage;
        [Tooltip("점수가 목표에 가까울수록 숫자가 원래 색에서 이 색으로 달아오른다.")]
        [SerializeField] private Color _hotGoldColor = new Color(1f, 0.17f, 0.84f);
        [Tooltip("전광판에 불이 붙은 동안의 숫자 색. 불꽃 위에서도 읽혀야 한다.")]
        [SerializeField] private Color _burningGoldColor = Color.white;
        [SerializeField] private Color _burningFlashColor = new Color(1f, 0.62f, 0.22f);

        private Vector2 _shakeRootRestPosition;
        private Color _calmGoldColor;
        private Material _calmGoldMaterial;
        private float _tiltDirection = 1f;
        private double _shownGold;
        private bool _isBurning;
        private Tween _rollUpTween;
        private Tween _goldPulse;
        private Tween _tiltTween;
        private Tween _shakeTween;
        private Tween _flashTween;

        public Vector3 RollGoldPosition
        {
            get { return _rollGoldText.rectTransform.position; }
        }

        public void BeginRoll()
        {
            _rollUpTween?.Kill();
            _goldPulse?.Kill();
            RenderGold(0);
            _sign.Dip();
            _isBurning = false;
            _rollGoldText.rectTransform.localScale = Vector3.one;
            _rollGoldText.color = _calmGoldColor;
            _rollGoldText.fontSharedMaterial = _calmGoldMaterial;
        }

        public void AddDiceScore(double score, float intensity, float rollUpSeconds)
        {
            RollUpTo(score, rollUpSeconds);
            HeatGold(intensity);
            _goldPulse?.Kill();
            _goldPulse = ScalePulse.Play(_rollGoldText.rectTransform, CalculateRestScale(intensity), DicePeakRatio, DicePulseSeconds);
            _sign.Pop(_diceScorePop * intensity);
        }

        public void BurnGold()
        {
            _isBurning = true;
            _rollGoldText.color = _burningGoldColor;
            _rollGoldText.fontSharedMaterial = _burningGoldMaterial;
        }

        // strength: 이 보너스로 점수가 크게 뛸수록 1에 가깝다.
        public void RaiseScore(double score, float intensity, float strength, float rollUpSeconds)
        {
            RollUpTo(score, rollUpSeconds);
            HeatGold(intensity);
            KickScore(intensity, strength);
        }

        public void KickScore(float intensity, float strength)
        {
            BounceGold(intensity, Mathf.Lerp(WeakBonusPeakRatio, StrongBonusPeakRatio, strength), BonusBounceSeconds);
            TiltGold(Mathf.Lerp(WeakTiltDegrees, StrongTiltDegrees, strength));
            _rollGoldJiggle.Jiggle(strength);
            _sign.Pop(strength);
        }

        public void ShowFinalGold(double gold, float intensity)
        {
            _rollUpTween?.Kill();
            RenderGold(gold);
            HeatGold(intensity);
            BounceGold(intensity, Mathf.Lerp(WeakFinalPeakRatio, StrongFinalPeakRatio, intensity), FinalBounceSeconds);
            TiltGold(Mathf.Lerp(WeakTiltDegrees, StrongTiltDegrees, intensity));
            _rollGoldJiggle.Jiggle(1f);
            _sign.Pop(Mathf.Max(_weakestFinalPop, intensity));
        }

        // 동전이 빠져나갈 때마다 숫자가 줄고 작아진다. drainedRatio: 지금까지 빠져나간 비율(0~1).
        public void DrainGold(double leftGold, float drainedRatio, float seconds)
        {
            RollUpTo(leftGold, seconds);
            _rollGoldText.color = Color.Lerp(_rollGoldText.color, _calmGoldColor, drainedRatio);
            float leftScale = Mathf.Lerp(1f, DrainedGoldScale, drainedRatio);
            _goldPulse?.Kill();
            _rollGoldText.rectTransform.localScale = new Vector3(leftScale * DrainWideRatio, leftScale * DrainFlatRatio, 1f);
            _goldPulse = _rollGoldText.rectTransform.DOScale(leftScale, seconds).SetEase(Ease.OutBack);
        }

        // 다음 굴림의 BeginRoll에서 다시 나타난다.
        public void VanishGold()
        {
            _goldPulse?.Kill();
            _goldPulse = _rollGoldText.rectTransform.DOScale(0f, VanishSeconds).SetEase(Ease.InBack);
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
            Color flashColor = _isBurning ? _burningFlashColor : Color.white;
            flashColor.a = FlashAlpha;
            _flashImage.color = flashColor;
            _flashTween = _flashImage.DOFade(0f, FlashFadeSeconds);
        }

        private void Awake()
        {
            _shakeRootRestPosition = _shakeRoot.anchoredPosition;
            _calmGoldColor = _rollGoldText.color;
            _calmGoldMaterial = _rollGoldText.fontSharedMaterial;
        }

        private static float CalculateRestScale(float intensity)
        {
            return Mathf.Lerp(1f, HotGoldScale, intensity);
        }

        private void RollUpTo(double score, float seconds)
        {
            _rollUpTween?.Kill();
            _rollUpTween = DOTween.To(() => _shownGold, RenderGold, score, seconds).SetEase(Ease.OutCubic);
        }

        private void RenderGold(double gold)
        {
            _shownGold = gold;
            _rollGoldText.text = GoldPrefix + NumberFormatter.Format(gold);
        }

        private void HeatGold(float intensity)
        {
            _rollGoldText.color = _isBurning ? _burningGoldColor : Color.Lerp(_calmGoldColor, _hotGoldColor, intensity);
        }

        private void BounceGold(float intensity, float peakRatio, float seconds)
        {
            _goldPulse?.Kill();
            _goldPulse = ScalePulse.PlayBounce(_rollGoldText.rectTransform, CalculateRestScale(intensity), peakRatio, seconds);
        }

        // 같은 쪽으로만 기울면 기계처럼 보여서 번갈아 기울인다.
        private void TiltGold(float degrees)
        {
            _tiltDirection = -_tiltDirection;
            _tiltTween?.Kill();
            _rollGoldText.rectTransform.localRotation = Quaternion.identity;
            _tiltTween = _rollGoldText.rectTransform.DOPunchRotation(new Vector3(0f, 0f, degrees * _tiltDirection), TiltSeconds, TiltVibrato, TiltElasticity);
        }

        private void OnDestroy()
        {
            _rollUpTween?.Kill();
            _goldPulse?.Kill();
            _tiltTween?.Kill();
            _shakeTween?.Kill();
            _flashTween?.Kill();
        }
    }
}
