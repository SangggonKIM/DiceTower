using System;
using DG.Tweening;
using Game.Core;
using Game.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 유리 전시대 하나. 유리 안에 주사위가 떠다니고, 받침 전광판에 등장 확률과 보유 개수를 보인다.
    public sealed class DiceStandView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const string CountPrefix = "x";
        private const float DimmestLight = 0.55f;
        private const float HueCycleSeconds = 5f;
        private const float DiceSpinDegrees = 360f;
        private const float HopHeight = 14f;
        private const float MaxCountScale = 0.7f;
        private const float MaxDiceScale = 0.6f;
        private const float MinArrivalSeconds = 0.45f;
        private const float MaxArrivalSeconds = 0.95f;

        [SerializeField] private RectTransform _floatingRoot;
        [SerializeField] private RectTransform _dice;
        [SerializeField] private Image _diceImage;
        [SerializeField] private Image _baseLight;
        [SerializeField] private Image _light;
        [SerializeField] private Image _halo;
        [SerializeField] private Image _rays;
        [SerializeField] private Image _flash;
        [SerializeField] private RectTransform _sheen;
        [Tooltip("빛이 유리를 스치는 왼쪽 끝과 오른쪽 끝.")]
        [SerializeField] private Vector2 _sheenTravel = new Vector2(-50f, 60f);
        [SerializeField, Min(0.05f)] private float _sheenSeconds = 0.55f;
        [SerializeField] private OneShotFlipbookView[] _sparkles;
        [SerializeField] private GlitterTextView _probabilityText;
        [SerializeField] private GlitterTextView _countText;
        [SerializeField] private PieceBurstView _pieces;
        [SerializeField, Min(0)] private int _maxPieceDistance = 60;

        private DiceStandLook _look;
        private Color _diceColor;
        private Sequence _idle;
        private Sequence _arriving;
        private float _arrivalGlow;
        private float _pulse;
        private int _shownCount;

        public event Action<DiceStandView, bool> OnHoverChanged;

        public DiceRow Dice { get; private set; }

        public Color DiceColor
        {
            get { return _diceColor; }
        }

        public void Exhibit(DiceRow dice, DiceStandLook look, float firstDelay)
        {
            Dice = dice;
            _look = look;
            _diceColor = ColorUtility.TryParseHtmlString(dice.Color, out Color parsedColor) ? parsedColor : Color.white;
            _diceImage.color = _diceColor;
            _diceImage.material = look.DiceMaterial;
            _probabilityText.ApplyLook(look, _diceColor);
            _countText.ApplyLook(look, Color.Lerp(_diceColor, Color.white, 0.55f));
            StartIdle(firstDelay);
        }

        public void ShowProbability(double probability)
        {
            _probabilityText.Text.text = NumberFormatter.FormatPercent(probability);
        }

        public void ShowCount(int count)
        {
            _shownCount = count;
            DrawCount(count);
        }

        // power: 0~1. 한꺼번에 많이 들어올수록 크고, 희귀한 종류는 같은 개수에도 더 크게 반응한다.
        public float ArrivalStrengthAt(float power)
        {
            return Mathf.Clamp01(power * _look.ArrivalPower);
        }

        public void PlayArrival(int count, float strength)
        {
            float seconds = Mathf.Lerp(MinArrivalSeconds, MaxArrivalSeconds, strength);
            int previousCount = _shownCount;
            _shownCount = count;
            StopArrival();
            _arriving = DOTween.Sequence()
                .SetUpdate(true)
                .Join(ScalePulse.PlayBounce(_countText.transform, 1f, 1f + (MaxCountScale * Mathf.Max(strength, 0.3f)), seconds))
                .Join(ValueTween.Create(previousCount, count, seconds * 0.5f, shownCount => DrawCount(Mathf.RoundToInt(shownCount))).SetEase(Ease.OutCubic))
                .Join(ScalePulse.PlayBounce(_dice, 1f, 1f + (MaxDiceScale * strength), seconds))
                .Join(_dice.DOPunchAnchorPos(Vector2.up * (HopHeight * strength), seconds, 3, 0.4f))
                .Join(ValueTween.Create(strength, 0f, seconds, glow => _arrivalGlow = glow).SetEase(Ease.InQuad))
                .Join(ValueTween.Create(strength * 0.8f, 0f, seconds * 0.7f, ShowFlash).SetEase(Ease.OutQuad))
                .Insert(0f, _dice.DOLocalRotate(new Vector3(0f, 0f, -DiceSpinDegrees), seconds * 0.8f, RotateMode.FastBeyond360).SetEase(Ease.OutBack))
                .OnComplete(StandStill);
            int pieceCount = Mathf.RoundToInt(_pieces.PieceCapacity * strength);
            _pieces.Burst(pieceCount, Mathf.Lerp(_maxPieceDistance * 0.5f, _maxPieceDistance, strength));
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnHoverChanged?.Invoke(this, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnHoverChanged?.Invoke(this, false);
        }

        private void OnEnable()
        {
            if (_look != null)
            {
                StartIdle(0f);
            }
        }

        private void OnDisable()
        {
            _idle?.Kill();
            StopArrival();
            DrawCount(_shownCount);
            foreach (OneShotFlipbookView sparkle in _sparkles)
            {
                sparkle.Hide();
            }
        }

        private void Update()
        {
            if (_look == null)
            {
                return;
            }

            float brightness = Mathf.Lerp(DimmestLight, 1f, _pulse) + _arrivalGlow;
            Color lightColor = HueCycle.Shift(_diceColor, _look.HueRange, Time.unscaledTime / HueCycleSeconds);
            _baseLight.color = lightColor;
            _light.color = WithAlpha(Color.Lerp(lightColor, Color.white, 0.35f), _look.LightAlpha * brightness);
            _halo.color = WithAlpha(lightColor, _look.HaloAlpha * brightness);
            _rays.color = WithAlpha(lightColor, _look.RaysAlpha * brightness);
        }

        // 떠다니기, 조명, 유리에 스치는 빛은 주기가 서로 달라서 되풀이가 눈에 띄지 않는다.
        private void StartIdle(float firstDelay)
        {
            _idle?.Kill();
            _idle = DOTween.Sequence()
                .SetUpdate(true)
                .AppendInterval(firstDelay)
                .Append(CreateFloat())
                .OnComplete(() => StartIdle(0f));
        }

        private Sequence CreateFloat()
        {
            float half = _look.FloatSeconds * 0.5f;
            Sequence floating = DOTween.Sequence()
                .Append(_floatingRoot.DOAnchorPosY(_look.FloatHeight, half).SetEase(Ease.InOutSine))
                .Append(_floatingRoot.DOAnchorPosY(-_look.FloatHeight, half * 2f).SetEase(Ease.InOutSine))
                .Append(_floatingRoot.DOAnchorPosY(0f, half).SetEase(Ease.InOutSine));
            float cycleSeconds = floating.Duration();
            floating.Insert(0f, _floatingRoot.DOLocalRotate(new Vector3(0f, 0f, _look.SwayDegrees), cycleSeconds * 0.25f).SetEase(Ease.InOutSine));
            floating.Insert(cycleSeconds * 0.25f, _floatingRoot.DOLocalRotate(new Vector3(0f, 0f, -_look.SwayDegrees), cycleSeconds * 0.5f).SetEase(Ease.InOutSine));
            floating.Insert(cycleSeconds * 0.75f, _floatingRoot.DOLocalRotate(Vector3.zero, cycleSeconds * 0.25f).SetEase(Ease.InOutSine));
            floating.Insert(0f, ValueTween.Create(0f, cycleSeconds / _look.PulseSeconds, cycleSeconds, ShowPulse));
            for (float sheenTime = 0f; sheenTime + _sheenSeconds < cycleSeconds; sheenTime += _sheenSeconds + _look.SheenRestSeconds)
            {
                floating.Insert(sheenTime, ValueTween.Create(_sheenTravel.x, _sheenTravel.y, _sheenSeconds, MoveSheen));
            }

            InsertSparkles(floating, cycleSeconds);
            return floating;
        }

        private void InsertSparkles(Sequence floating, float cycleSeconds)
        {
            if (_look.SparkleGapSeconds <= 0f)
            {
                return;
            }

            int sparkleOrder = 0;
            for (float time = _look.SparkleGapSeconds * 0.5f; time < cycleSeconds; time += _look.SparkleGapSeconds)
            {
                floating.Insert(time, _sparkles[sparkleOrder % _sparkles.Length].CreatePlayTween());
                sparkleOrder++;
            }
        }

        private void ShowPulse(float passedPulses)
        {
            _pulse = 0.5f - (0.5f * Mathf.Cos(passedPulses * Mathf.PI * 2f));
        }

        private void MoveSheen(float horizontalPosition)
        {
            _sheen.anchoredPosition = PixelGrid.Snap(new Vector2(horizontalPosition, 0f));
        }

        private void StopArrival()
        {
            _arriving?.Kill();
            StandStill();
        }

        private void StandStill()
        {
            _countText.transform.localScale = Vector3.one;
            _dice.localScale = Vector3.one;
            _dice.localRotation = Quaternion.identity;
            _dice.anchoredPosition = Vector2.zero;
            _arrivalGlow = 0f;
            ShowFlash(0f);
        }

        private void DrawCount(int count)
        {
            _countText.Text.text = CountPrefix + count;
        }

        private void ShowFlash(float alpha)
        {
            _flash.enabled = alpha > 0f;
            _flash.color = WithAlpha(Color.Lerp(_diceColor, Color.white, 0.6f), alpha);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }
    }
}
