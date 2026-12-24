using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 뚜껑이 닫히면 통 전체(유리·뚜껑·주사위)를 입구 높이를 축으로 좌우로 스윙한다. 물리 벽은 그대로라 보이기만 기운다.
    // 충전은 게이지가 오를수록 크고 빠르게, 빠른 굴림은 정해진 세기로 흔들고, 던지는 순간 통을 들었다 내려놓는다.
    public sealed class TubSwingView : ViewBase, ITubSwing
    {
        [SerializeField] private Transform _tubRoot;
        [SerializeField] private Vector2 _swingPivot = new Vector2(-0.09f, 3f);
        [SerializeField] private Vector2 _floorCenter = new Vector2(-0.09f, -5.28f);

        [Header("스윙 (약함 → 셈)")]
        [SerializeField] private float _weakDegrees = 4f;
        [SerializeField] private float _strongDegrees = 9f;
        [SerializeField] private float _weakTurnSeconds = 0.2f;
        [SerializeField] private float _strongTurnSeconds = 0.14f;
        [SerializeField] private float _sideShift = 0.12f;
        [Tooltip("빠른 굴림·자동 굴림은 게이지가 없어서 이 세기로 흔든다.")]
        [SerializeField, Range(0f, 1f)] private float _quickStrength = 0.55f;

        [Header("뚜껑이 닫힐 때 눌림")]
        [SerializeField] private float _closeSquash = 0.045f;
        [SerializeField] private float _closeSquashSeconds = 0.24f;

        [Header("던질 때")]
        [SerializeField] private float _tossLift = 0.36f;
        [SerializeField] private float _tossRiseSeconds = 0.08f;
        [SerializeField] private float _tossFallSeconds = 0.11f;
        [SerializeField] private float _tossSquash = 0.06f;
        [SerializeField] private float _tossSquashSeconds = 0.3f;

        [Header("취소할 때")]
        [SerializeField] private float _calmSeconds = 0.22f;

        private IChargeRollInput _chargeRollInput;
        private ITubLidEvents _lidEvents;
        private float _maxGaugeValue;
        private float _degrees;
        private float _lift;
        private float _squash;
        private Tween _swinging;
        private Tween _squashing;

        public event Action<TubSwingTurn> OnSwingTurned;

        public event Action OnTossLanded;

        public bool IsSwinging { get; private set; }

        public float Lean
        {
            get { return Mathf.Clamp(_degrees / _strongDegrees, -1f, 1f); }
        }

        private bool IsShaking
        {
            get { return _chargeRollInput.Phase == RollPhase.Charging || _chargeRollInput.Phase == RollPhase.Shaking; }
        }

        public void Construct(IChargeRollInput chargeRollInput, ITubLidEvents lidEvents, float maxGaugeValue)
        {
            _chargeRollInput = chargeRollInput;
            _lidEvents = lidEvents;
            _maxGaugeValue = maxGaugeValue;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _lidEvents.OnLidClosed += StartSwing;
            _chargeRollInput.OnPhaseChanged += StopSwingAfterShake;
        }

        protected override void Unsubscribe()
        {
            _lidEvents.OnLidClosed -= StartSwing;
            _chargeRollInput.OnPhaseChanged -= StopSwingAfterShake;
            _swinging?.Kill();
            _squashing?.Kill();
            IsSwinging = false;
            _degrees = 0f;
            _lift = 0f;
            _squash = 0f;
            DrawTub();
        }

        private void StartSwing()
        {
            BounceSquash(_closeSquash, _closeSquashSeconds);
            if (!IsShaking)
            {
                return;
            }

            IsSwinging = true;
            int firstSide = UnityEngine.Random.value < 0.5f ? -1 : 1;
            SwingTo(firstSide, 0.5f);
        }

        private void SwingTo(int side, float distanceRatio)
        {
            float strength = CalculateStrength();
            float degrees = side * Mathf.Lerp(_weakDegrees, _strongDegrees, strength);
            float seconds = Mathf.Lerp(_weakTurnSeconds, _strongTurnSeconds, strength) * distanceRatio;
            _swinging?.Kill();
            // 충전 게이지가 실제 시간으로 차므로, 충전 중에는 배속(SPEED)과 상관없이 같은 박자로 흔든다.
            _swinging = DOTween.To(() => _degrees, TiltTub, degrees, seconds)
                .SetEase(Ease.InOutSine)
                .SetUpdate(_chargeRollInput.Phase == RollPhase.Charging)
                .OnComplete(() => TurnBack(side, strength));
        }

        private void TurnBack(int side, float strength)
        {
            OnSwingTurned?.Invoke(new TubSwingTurn(side, strength));
            SwingTo(-side, 1f);
        }

        private float CalculateStrength()
        {
            return _chargeRollInput.Phase == RollPhase.Charging
                ? Mathf.Clamp01((float)_chargeRollInput.ChargeGaugeValue / _maxGaugeValue)
                : _quickStrength;
        }

        private void StopSwingAfterShake(RollPhase phase)
        {
            if (phase == RollPhase.Settling)
            {
                IsSwinging = false;
                _swinging?.Kill();
                _swinging = CreateTossSequence();
            }
            else if (phase == RollPhase.Idle && IsSwinging)
            {
                IsSwinging = false;
                _swinging?.Kill();
                _swinging = DOTween.To(() => _degrees, TiltTub, 0f, _calmSeconds).SetEase(Ease.OutBack);
            }
        }

        private Sequence CreateTossSequence()
        {
            return DOTween.Sequence()
                .Append(DOTween.To(() => _lift, LiftTub, _tossLift, _tossRiseSeconds).SetEase(Ease.OutQuad))
                .Join(DOTween.To(() => _degrees, TiltTub, 0f, _tossRiseSeconds).SetEase(Ease.OutSine))
                .Append(DOTween.To(() => _lift, LiftTub, 0f, _tossFallSeconds).SetEase(Ease.InQuad))
                .AppendCallback(LandToss);
        }

        private void LandToss()
        {
            BounceSquash(_tossSquash, _tossSquashSeconds);
            OnTossLanded?.Invoke();
        }

        private void BounceSquash(float squash, float seconds)
        {
            _squashing?.Kill();
            _squash = squash;
            _squashing = DOTween.To(() => _squash, SquashTub, 0f, seconds).SetEase(Ease.OutElastic);
        }

        private void TiltTub(float degrees)
        {
            _degrees = degrees;
            DrawTub();
        }

        private void LiftTub(float lift)
        {
            _lift = lift;
            DrawTub();
        }

        private void SquashTub(float squash)
        {
            _squash = squash;
            DrawTub();
        }

        // 바닥을 붙인 채 누르고, 그다음 축을 중심으로 돌린다.
        private void DrawTub()
        {
            Vector3 pivot = _swingPivot;
            Vector3 floor = _floorCenter;
            var scale = new Vector3(1f + (_squash * 0.5f), 1f - _squash, 1f);
            Quaternion rotation = Quaternion.Euler(0f, 0f, _degrees);
            var offset = new Vector3(Lean * _sideShift, _lift, 0f);
            _tubRoot.localScale = scale;
            _tubRoot.SetLocalPositionAndRotation((rotation * (floor - Vector3.Scale(scale, floor) - pivot)) + pivot + offset, rotation);
        }
    }
}
