using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 동전이 총 재화에 들어갈 때마다 숫자가 눌렸다 튀어 오르며 출렁이고, 번 골드가 클수록 파티클과 흔들림이 커진다.
    public sealed class GoldGainEffects : ViewBase
    {
        private const float SquashSeconds = 0.035f;
        private const float StretchSeconds = 0.055f;
        private const float WideningPerStretch = 0.6f;
        private const float FlatteningPerStretch = 0.45f;
        private const float ElasticAmplitude = 1f;
        private const float ElasticPeriod = 0.32f;
        private const int TiltVibrato = 8;
        private const float TiltElasticity = 0.9f;
        private const int PanelVibrato = 10;
        private const float PanelElasticity = 0.6f;
        private const float ColorFadeSeconds = 0.5f;

        [SerializeField] private TMP_Text _goldText;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private MarqueeSignView _sign;
        [Tooltip("정산 앞쪽 동전은 이 비율만큼만 세게 튀고, 마지막 동전에서 가장 세다.")]
        [SerializeField, Range(0f, 1f)] private float _firstWaveRatio = 0.45f;
        [Header("번 골드가 적을 때(x) → 목표에 가까울 때(y)")]
        [SerializeField] private Vector2 _stretch = new Vector2(0.16f, 0.42f);
        [SerializeField] private Vector2 _lastStretch = new Vector2(0.3f, 0.85f);
        [SerializeField] private Vector2 _tiltDegrees = new Vector2(2f, 8f);
        [Tooltip("동전에 밀려 패널이 왼쪽으로 밀리는 거리(px).")]
        [SerializeField] private Vector2 _panelPush = new Vector2(3f, 14f);
        [SerializeField] private Vector2 _lastPanelPush = new Vector2(6f, 34f);
        [SerializeField] private Vector2 _particleCount = new Vector2(3f, 16f);
        [SerializeField] private Vector2 _lastParticleCount = new Vector2(8f, 90f);
        [SerializeField] private Vector2 _particleSpeed = new Vector2(1.4f, 4.2f);
        [SerializeField] private Vector2 _screenShake = new Vector2(0f, 0.05f);
        [SerializeField] private Vector2 _lastScreenShake = new Vector2(0.01f, 0.2f);
        [SerializeField] private Vector2 _lastFlashAlpha = new Vector2(0f, 0.1f);
        [Header("시간과 색")]
        [SerializeField, Min(0.05f)] private float _ringSeconds = 0.45f;
        [SerializeField, Min(0.05f)] private float _lastRingSeconds = 0.8f;
        [SerializeField] private Color _hitColor = Color.white;
        [SerializeField] private Color _particleColor = new Color(1f, 0.82f, 0.15f);

        private IPayoutEvents _payoutEvents;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;
        private Vector2 _panelRestPosition;
        private Color _restColor;
        private float _payoutIntensity;
        private Sequence _bounceSequence;
        private Tween _tiltTween;
        private Tween _panelTween;
        private Tween _colorTween;

        public void Construct(IPayoutEvents payoutEvents, IGameFeel gameFeel, IParticleBurstSpawner particleBurstSpawner)
        {
            _payoutEvents = payoutEvents;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _payoutEvents.OnPayoutStarted += KeepIntensity;
            _payoutEvents.OnCoinWaveArrived += HitGold;
        }

        protected override void Unsubscribe()
        {
            _payoutEvents.OnPayoutStarted -= KeepIntensity;
            _payoutEvents.OnCoinWaveArrived -= HitGold;
            StopMotion();
        }

        private static float PickByStrength(Vector2 weakToStrong, float strength)
        {
            return Mathf.Lerp(weakToStrong.x, weakToStrong.y, strength);
        }

        private void Awake()
        {
            _panelRestPosition = _panel.anchoredPosition;
            _restColor = _goldText.color;
        }

        private void KeepIntensity(Payout payout)
        {
            _payoutIntensity = payout.Intensity;
        }

        private void HitGold(int arrivedWaveCount, int waveCount)
        {
            bool isLast = arrivedWaveCount == waveCount;
            float strength = _payoutIntensity * Mathf.Lerp(_firstWaveRatio, 1f, (float)arrivedWaveCount / waveCount);
            StopMotion();
            BounceGold(PickByStrength(isLast ? _lastStretch : _stretch, strength), isLast ? _lastRingSeconds : _ringSeconds);
            TiltGold(PickByStrength(_tiltDegrees, strength) * (arrivedWaveCount % 2 == 0 ? 1f : -1f));
            PushPanel(PickByStrength(isLast ? _lastPanelPush : _panelPush, strength));
            _sign.Pop(strength);
            _goldText.color = _hitColor;
            _colorTween = _goldText.DOColor(_restColor, ColorFadeSeconds);

            int particleCount = Mathf.RoundToInt(PickByStrength(isLast ? _lastParticleCount : _particleCount, strength));
            _particleBurstSpawner.Burst(_goldText.rectTransform.position, _particleColor, particleCount, PickByStrength(_particleSpeed, strength));
            _gameFeel.AddScreenShake(PickByStrength(isLast ? _lastScreenShake : _screenShake, strength));
            if (isLast)
            {
                _gameFeel.FlashScreen(_particleColor, PickByStrength(_lastFlashAlpha, strength));
            }
        }

        // 납작하게 눌렸다가 위로 쭉 늘어난 뒤 출렁이며 제 크기로 돌아온다.
        private void BounceGold(float stretch, float ringSeconds)
        {
            RectTransform goldTransform = _goldText.rectTransform;
            var squashedScale = new Vector3(1f + (stretch * WideningPerStretch), 1f - (stretch * FlatteningPerStretch), 1f);
            var stretchedScale = new Vector3(1f + (stretch * WideningPerStretch), 1f + stretch, 1f);
            _bounceSequence = DOTween.Sequence()
                .Append(goldTransform.DOScale(squashedScale, SquashSeconds).SetEase(Ease.OutQuad))
                .Append(goldTransform.DOScale(stretchedScale, StretchSeconds).SetEase(Ease.OutQuad))
                .Append(goldTransform.DOScale(1f, ringSeconds).SetEase(Ease.OutElastic, ElasticAmplitude, ElasticPeriod));
        }

        private void TiltGold(float degrees)
        {
            _goldText.rectTransform.localRotation = Quaternion.identity;
            _tiltTween = _goldText.rectTransform.DOPunchRotation(new Vector3(0f, 0f, degrees), _ringSeconds, TiltVibrato, TiltElasticity);
        }

        private void PushPanel(float pixels)
        {
            _panel.anchoredPosition = _panelRestPosition;
            _panelTween = _panel.DOPunchAnchorPos(Vector2.left * pixels, _ringSeconds, PanelVibrato, PanelElasticity);
        }

        private void StopMotion()
        {
            _bounceSequence?.Kill();
            _tiltTween?.Kill();
            _panelTween?.Kill();
            _colorTween?.Kill();
        }

        private void OnDestroy()
        {
            StopMotion();
        }
    }
}
