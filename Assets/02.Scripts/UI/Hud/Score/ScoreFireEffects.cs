using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Game.UI
{
    // 최고 굴림을 크게 넘기면 이번 굴림 전광판이 불덩어리로 달아오른다. 점수가 더 뛸 때마다 불길이 치솟고, 동전이 빠져나가면 꺼지며 잔불이 남는다.
    public sealed class ScoreFireEffects : ViewBase
    {
        private const float IgniteSeconds = 0.5f;
        private const float HeatSeconds = 0.25f;
        private const float HeatOvershoot = 2.2f;
        private const float FlareSeconds = 0.45f;
        private const float SkippedPayoutSeconds = 1f;
        // 불길이 치솟을 여유를 남긴다. 셰이더는 알파(0~1)를 불 높이로 읽는다.
        private const float MaxRestingFlame = 0.78f;
        // 이 세기부터 전광판 테두리가 불색에 다 묻힌다.
        private const float BorderMeltFlame = 0.3f;

        [Tooltip("PixelFire 재질을 쓰는 그림. 색의 알파가 불의 세기다.")]
        [SerializeField] private Image _flameImage;
        [SerializeField] private ScoreFireHeat _heat = new ScoreFireHeat();
        [Tooltip("점수가 뛸 때 불길이 잠깐 더 치솟는 높이.")]
        [SerializeField, Range(0f, 1f)] private float _flareHeight = 0.3f;
        [Tooltip("동전 정산 시간 중 이 비율이 지나면 잔불만 남는다.")]
        [SerializeField, Range(0.1f, 1f)] private float _burnDownRatio = 0.55f;
        [SerializeField, Range(0f, 0.5f)] private float _lingeringHeat = 0.2f;
        [Tooltip("잔불이 남아 있는 시간. 정산이 끝난 뒤에도 이어진다.")]
        [SerializeField, Min(0f)] private float _lingeringSeconds = 1.8f;
        [Tooltip("타는 동안 불색으로 물드는 전광판 테두리.")]
        [SerializeField] private Outline[] _panelBorders;
        [SerializeField] private Color _burningBorderColor = new Color(0.94f, 0.17f, 0.24f);
        [Header("약하게 탈 때(x) → 가장 크게 탈 때(y)")]
        [SerializeField] private Vector2 _igniteShake = new Vector2(0.06f, 0.2f);
        [SerializeField] private Vector2 _igniteFlashAlpha = new Vector2(0.01f, 0.05f);
        [SerializeField] private Vector2 _igniteHitstopSeconds = new Vector2(0.03f, 0.08f);
        [SerializeField] private Vector2 _igniteSparkCount = new Vector2(8f, 30f);
        [SerializeField] private Vector2 _burningShake = new Vector2(0f, 0.025f);
        [SerializeField] private Vector2 _emberCount = new Vector2(1f, 4f);
        [SerializeField, Min(0.02f)] private float _emberGapSeconds = 0.08f;
        [SerializeField] private float _emberSpeed = 1.8f;
        [SerializeField] private Color _emberColor = new Color(1f, 0.43f, 0.13f);
        [SerializeField] private Color _brightEmberColor = new Color(1f, 0.86f, 0.4f);
        [Header("소리")]
        [SerializeField] private SfxData _igniteSfx;
        [SerializeField] private SfxData _burningSfx;
        [SerializeField] private SfxData _flareSfx;
        [SerializeField] private SfxIntensityData _flareIntensity;
        [SerializeField] private SfxData _burnOutSfx;

        private GameState _state;
        private IPayoutEvents _payoutEvents;
        private ISfxPlayer _sfxPlayer;
        private ISfxLoopPlayer _sfxLoopPlayer;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;
        private double _bestGold;
        private float _targetHeat;
        private float _shownHeat;
        private float _flare;
        private float _secondsToNextEmber;
        private bool _isBurning;
        private bool _isBurningSoundOn;
        private Color _restBorderColor;
        private Tween _heatTween;
        private Tween _flareTween;

        public event Action OnIgnited;

        public void Construct(
            GameState state,
            IPayoutEvents payoutEvents,
            ISfxPlayer sfxPlayer,
            ISfxLoopPlayer sfxLoopPlayer,
            IGameFeel gameFeel,
            IParticleBurstSpawner particleBurstSpawner)
        {
            _state = state;
            _payoutEvents = payoutEvents;
            _sfxPlayer = sfxPlayer;
            _sfxLoopPlayer = sfxLoopPlayer;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            CompleteBinding();
        }

        // 한 굴림 안에서는 점수가 오르기만 하므로 불도 커지기만 한다.
        public void FeedFire(double score)
        {
            RaiseHeat(_heat.Calculate(score, _bestGold));
        }

        public void BlazeUp()
        {
            RaiseHeat(1f);
        }

        // GameState의 최고 굴림은 연출이 시작되기 전에 이미 바뀌므로, 굴림이 끝날 때마다 따로 기억해 다음 굴림과 견준다.
        public void FinishRoll()
        {
            _bestGold = _state.BestRollGold;
            BurnOut(SkippedPayoutSeconds);
        }

        protected override void Subscribe()
        {
            _bestGold = _state.BestRollGold;
            _restBorderColor = _panelBorders[0].effectColor;
            _payoutEvents.OnPayoutStarted += BurnOutDuringPayout;
            PutOut();
        }

        protected override void Unsubscribe()
        {
            _payoutEvents.OnPayoutStarted -= BurnOutDuringPayout;
            PutOut();
        }

        private static float PickByHeat(Vector2 weakToStrong, float heat)
        {
            return Mathf.Lerp(weakToStrong.x, weakToStrong.y, heat);
        }

        private void RaiseHeat(float heat)
        {
            if (heat <= 0f || heat < _targetHeat)
            {
                return;
            }

            _targetHeat = heat;
            if (_isBurning)
            {
                _sfxPlayer.PlaySfx(_flareSfx, _flareIntensity.ShapeAtIntensity(heat));
                MoveHeat(heat, HeatSeconds);
                FlareUp();
                return;
            }

            Ignite();
            MoveHeat(heat, IgniteSeconds);
            KickUpSparks();
        }

        private void Ignite()
        {
            _isBurning = true;
            _isBurningSoundOn = true;
            _flameImage.enabled = true;
            _secondsToNextEmber = 0f;
            _sfxPlayer.PlaySfx(_igniteSfx);
            _sfxLoopPlayer.PlaySfxLoop(_burningSfx);
            _gameFeel.Hitstop(PickByHeat(_igniteHitstopSeconds, _targetHeat));
            OnIgnited?.Invoke();
        }

        private void FlareUp()
        {
            KickUpSparks();
            _flareTween?.Kill();
            _flare = _flareHeight;
            _flareTween = DOTween.To(() => _flare, flare => _flare = flare, 0f, FlareSeconds).SetEase(Ease.OutQuad);
        }

        private void KickUpSparks()
        {
            _gameFeel.AddScreenShake(PickByHeat(_igniteShake, _targetHeat));
            _gameFeel.FlashScreen(_emberColor, PickByHeat(_igniteFlashAlpha, _targetHeat));
            EmitEmbers(Mathf.RoundToInt(PickByHeat(_igniteSparkCount, _targetHeat)));
        }

        private void MoveHeat(float heat, float seconds)
        {
            _heatTween?.Kill();
            _heatTween = DOTween.To(() => _shownHeat, shownHeat => _shownHeat = shownHeat, heat, seconds).SetEase(Ease.OutBack, HeatOvershoot);
        }

        private void BurnOutDuringPayout(Payout payout)
        {
            BurnOut(payout.Seconds);
        }

        // 흔들기 소리가 같은 자리를 쓰므로 타는 소리는 정산 안에서 멈추고, 잔불은 소리 없이 남는다.
        private void BurnOut(float payoutSeconds)
        {
            if (!_isBurning)
            {
                return;
            }

            _isBurning = false;
            _targetHeat = 0f;
            _sfxPlayer.PlaySfx(_burnOutSfx);
            _heatTween?.Kill();
            _heatTween = DOTween.Sequence()
                .Append(DOTween.To(() => _shownHeat, shownHeat => _shownHeat = shownHeat, _lingeringHeat, payoutSeconds * _burnDownRatio).SetEase(Ease.OutQuad))
                .AppendCallback(StopBurningSound)
                .Append(DOTween.To(() => _shownHeat, shownHeat => _shownHeat = shownHeat, 0f, _lingeringSeconds).SetEase(Ease.InQuad))
                .OnComplete(PutOut);
        }

        private void PutOut()
        {
            _heatTween?.Kill();
            _flareTween?.Kill();
            _targetHeat = 0f;
            _shownHeat = 0f;
            _flare = 0f;
            _isBurning = false;
            _flameImage.enabled = false;
            StopBurningSound();
            TintBorders(0f);
        }

        // 흔들기 소리와 같은 자리를 쓰므로 내가 낸 소리일 때만 멈춘다.
        private void StopBurningSound()
        {
            if (_isBurningSoundOn)
            {
                _isBurningSoundOn = false;
                _sfxLoopPlayer.StopSfxLoop();
            }
        }

        private void TintBorders(float flame)
        {
            foreach (Outline border in _panelBorders)
            {
                border.effectColor = Color.Lerp(_restBorderColor, _burningBorderColor, flame / BorderMeltFlame);
            }
        }

        private void Update()
        {
            if (!_flameImage.enabled)
            {
                return;
            }

            float flame = Mathf.Clamp01((_shownHeat * MaxRestingFlame) + _flare);
            _flameImage.color = new Color(1f, 1f, 1f, flame);
            TintBorders(flame);
            if (_isBurningSoundOn)
            {
                _sfxLoopPlayer.ShapeSfxLoop(new SfxShape(Mathf.Sqrt(Mathf.Max(0f, _shownHeat)), 1f));
            }

            if (_isBurning)
            {
                KeepBurning();
            }
        }

        private void KeepBurning()
        {
            _secondsToNextEmber -= Time.deltaTime;
            if (_secondsToNextEmber > 0f)
            {
                return;
            }

            _secondsToNextEmber = _emberGapSeconds;
            EmitEmbers(Mathf.RoundToInt(PickByHeat(_emberCount, _shownHeat)));
            _gameFeel.AddScreenShake(PickByHeat(_burningShake, _shownHeat));
        }

        // 불씨는 불덩어리와 불길이 만나는 높이에서 튄다.
        private void EmitEmbers(int count)
        {
            Rect flameRect = _flameImage.rectTransform.rect;
            for (int emberIndex = 0; emberIndex < count; emberIndex++)
            {
                var localPosition = new Vector3(Random.Range(flameRect.xMin, flameRect.xMax), Random.Range(flameRect.center.y, flameRect.yMax), 0f);
                Color emberColor = Color.Lerp(_emberColor, _brightEmberColor, Random.value);
                _particleBurstSpawner.Burst(_flameImage.rectTransform.TransformPoint(localPosition), emberColor, 1, _emberSpeed);
            }
        }

        private void OnDestroy()
        {
            _heatTween?.Kill();
            _flareTween?.Kill();
        }
    }
}
