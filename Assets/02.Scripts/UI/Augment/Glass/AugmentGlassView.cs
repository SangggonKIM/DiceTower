using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Outgame.Augment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 11절: 다음 증강까지의 게이지(로그 스케일)를 술잔에 찬 술로 보인다. 가득 차면 넘칠 듯 번쩍이고 바닥으로 빠진 뒤 다시 찬다.
    public sealed class AugmentGlassView : ViewBase, ILiquorSurface, ILiquorEvents
    {
        private const string NextThresholdPrefix = "다음 ";
        private const float SameFillTolerance = 0.0005f;

        [SerializeField] private TMP_Text _nextThresholdText;
        [SerializeField] private TextPopMotion _nextThresholdPop;
        [SerializeField] private RectTransform _glass;
        [SerializeField] private Image _glassFront;
        [SerializeField] private LivingIconView _livingGlass;
        [SerializeField] private LiquorLayer _liquorBehindIce;
        [SerializeField] private LiquorLayer _liquorOverIce;
        [SerializeField] private RectTransform _drops;
        [SerializeField] private PieceBurstView _dropBurst;
        [SerializeField] private Image _puddle;
        [SerializeField] private LiquorSloshMotion _slosh;

        [Header("차오르기")]
        [SerializeField, Min(0.05f)] private float _pourSeconds = 0.9f;
        [Tooltip("게이지가 한 번에 이만큼 차면 가장 크게 출렁인다.")]
        [SerializeField, Range(0.05f, 1f)] private float _fullKickFill = 0.4f;

        [Header("가득 참 → 바닥으로 빠짐")]
        [SerializeField, Min(0.05f)] private float _brimSeconds = 0.45f;
        [SerializeField, Min(0f)] private float _brimHoldSeconds = 0.35f;
        [SerializeField, Min(0.05f)] private float _drainSeconds = 0.8f;
        [SerializeField, Min(0f)] private float _emptyHoldSeconds = 0.35f;
        [SerializeField, Min(0f)] private float _overflowDropDistance = 34f;
        [SerializeField, Min(0f)] private float _splashDropDistance = 16f;
        [SerializeField] private Vector3 _punchScale = new Vector3(0.025f, 0.05f, 0f);
        [SerializeField] private float _punchDegrees = 2f;
        [SerializeField, Range(0f, 1f)] private float _puddleOpacity = 0.85f;
        [SerializeField, Min(0f)] private float _puddleStartScale = 0.55f;

        private AugmentManager _augmentManager;
        private Tween _filling;
        private Tween _punching;
        private Tween _spilling;
        private float _fill;
        private float _targetFill;
        private float _restoredFill;
        private float _flash;
        private float _glassScale;
        private int _shownReachedCount;
        private bool _isDraining;

        public event Action<float> OnRiseStarted;

        public event Action OnRiseEnded;

        public event Action OnBrimmed;

        public event Action OnDrainStarted;

        public event Action OnInterrupted;

        public GlassShape Shape { get; private set; }

        public LiquorPose Pose { get; private set; }

        public void Construct(AugmentManager augmentManager)
        {
            _augmentManager = augmentManager;
            Shape = new GlassShape(_liquorBehindIce.material);
            _glassScale = _glass.localScale.x;
            _shownReachedCount = CountReachedThresholds(_augmentManager.CalculateProgress());
            ShowPose();
            CompleteBinding();
        }

        public void Splash(float strength)
        {
            _slosh.Kick(strength);
            Punch(strength);
            BurstDrops(strength, _splashDropDistance);
        }

        protected override void Subscribe()
        {
            _livingGlass.Wake(_glassFront.sprite);
            _augmentManager.OnProgressChanged += RenderProgress;
            _restoredFill = (float)_augmentManager.CalculateProgress().ProgressRatio;
            RenderProgress();
        }

        protected override void Unsubscribe()
        {
            _augmentManager.OnProgressChanged -= RenderProgress;
            _filling?.Kill();
            _punching?.Kill();
            _spilling?.Kill();
            _slosh.Stop();
            _isDraining = false;
            _targetFill = _fill;
            _flash = 0f;
            OnInterrupted?.Invoke();
        }

        private void Update()
        {
            if (Shape == null)
            {
                return;
            }

            _slosh.Advance(Time.unscaledDeltaTime);
            ShowPose();
        }

        private static int CountReachedThresholds(AugmentProgress progress)
        {
            return progress.OwnedCount + progress.PendingPickCount;
        }

        private void RenderProgress()
        {
            AugmentProgress progress = _augmentManager.CalculateProgress();
            _nextThresholdText.text = NextThresholdPrefix + NumberFormatter.Format(progress.NextThreshold);

            float fill = (float)progress.ProgressRatio;
            int reachedCount = CountReachedThresholds(progress);
            bool isFilledUp = reachedCount > _shownReachedCount;
            bool isSameFill = Mathf.Abs(fill - _targetFill) < SameFillTolerance;
            _shownReachedCount = reachedCount;
            _targetFill = fill;
            if (isFilledUp)
            {
                _nextThresholdPop.Play();
            }

            if (_isDraining)
            {
                return;
            }

            if (isFilledUp)
            {
                FillUpAndDrain();
            }
            else if (!isSameFill)
            {
                PourToTarget();
            }
        }

        private void PourToTarget()
        {
            _filling?.Kill();
            _slosh.Kick(Mathf.Clamp01(Mathf.Abs(_targetFill - _fill) / _fullKickFill));
            _filling = FillTo(_targetFill, _pourSeconds, Ease.OutBack).OnComplete(EndRise);
            if (_targetFill > _fill)
            {
                AnnounceRise(_targetFill);
            }
            else
            {
                OnRiseEnded?.Invoke();
            }
        }

        private void AnnounceRise(float fill)
        {
            OnRiseStarted?.Invoke(fill - Mathf.Max(_fill, _restoredFill));
        }

        private void EndRise()
        {
            _restoredFill = 0f;
            OnRiseEnded?.Invoke();
        }

        private void FillUpAndDrain()
        {
            _filling?.Kill();
            _isDraining = true;
            _filling = DOTween.Sequence()
                .SetUpdate(true)
                .Append(FillTo(1f, _brimSeconds, Ease.InQuad))
                .AppendCallback(Overflow)
                .Append(ValueTween.Create(1f, 0f, _brimHoldSeconds, flash => _flash = flash))
                .AppendCallback(SpillPuddle)
                .Append(FillTo(0f, _drainSeconds, Ease.InQuad))
                .AppendInterval(_emptyHoldSeconds)
                .AppendCallback(PourAgain);
            AnnounceRise(1f);
            _restoredFill = 0f;
        }

        private void Overflow()
        {
            _slosh.Kick(1f);
            _livingGlass.Flare();
            Punch(1f);
            BurstDrops(1f, _overflowDropDistance);
            OnBrimmed?.Invoke();
        }

        private void PourAgain()
        {
            _isDraining = false;
            PourToTarget();
        }

        // 시퀀스에 미리 넣어도 시작하는 순간의 높이에서 출발하도록 getter로 읽는다.
        private Tween FillTo(float fill, float seconds, Ease ease)
        {
            return DOTween.To(() => _fill, value => _fill = value, fill, seconds).SetEase(ease).SetUpdate(true);
        }

        private void Punch(float strength)
        {
            _punching?.Kill();
            _glass.localScale = Vector3.one * _glassScale;
            _glass.localRotation = Quaternion.identity;
            _punching = DOTween.Sequence()
                .SetUpdate(true)
                .Join(_glass.DOPunchScale(_punchScale * (_glassScale * strength), 0.5f, 7, 0.6f))
                .Join(_glass.DOPunchRotation(new Vector3(0f, 0f, _punchDegrees * strength), 0.6f, 8, 0.7f));
        }

        private void BurstDrops(float strength, float distance)
        {
            _drops.anchoredPosition = new Vector2(Shape.CenterX, Pose.Level);
            _dropBurst.Burst(Mathf.CeilToInt(_dropBurst.PieceCapacity * strength), distance);
        }

        private void SpillPuddle()
        {
            _spilling?.Kill();
            _spilling = ValueTween.Create(0f, 1f, _drainSeconds + _emptyHoldSeconds, RenderPuddle).SetUpdate(true);
            OnDrainStarted?.Invoke();
        }

        private void RenderPuddle(float progress)
        {
            float spread = DOVirtual.EasedValue(_puddleStartScale, 1f, progress, Ease.OutCubic);
            _puddle.rectTransform.localScale = new Vector3(spread, 1f, 1f);
            Color color = _puddle.color;
            color.a = Mathf.Sin(progress * Mathf.PI) * _puddleOpacity;
            _puddle.color = color;
        }

        private void ShowPose()
        {
            Pose = _slosh.PoseAt(Shape.LevelAt(_fill), Shape);
            _liquorBehindIce.Show(Pose, _flash);
            _liquorOverIce.Show(Pose, _flash);
        }
    }
}
