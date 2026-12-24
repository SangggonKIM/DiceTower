using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Game.UI
{
    // 최고 굴림을 크게 넘기면 이번 굴림 전광판에 불이 붙는다. 점수가 더 뛸 때마다 불길이 치솟고, 동전이 빠져나가면 사그라든다.
    public sealed class ScoreFireEffects : ViewBase
    {
        private const float HeatSeconds = 0.18f;
        private const float FlareSeconds = 0.4f;
        // 불길이 치솟을 여유를 남긴다. 셰이더는 알파(0~1)를 불 높이로 읽는다.
        private const float MaxRestingFlame = 0.78f;

        [Tooltip("PixelFire 재질을 쓰는 그림. 색의 알파가 불의 세기다.")]
        [SerializeField] private Image _flameImage;
        [SerializeField] private ScoreFireHeat _heat = new ScoreFireHeat();
        [Tooltip("점수가 뛸 때 불길이 잠깐 더 치솟는 높이.")]
        [SerializeField, Range(0f, 1f)] private float _flareHeight = 0.3f;
        [Tooltip("동전 정산 시간 중 이 비율이 지나면 불이 다 꺼진다.")]
        [SerializeField, Range(0.1f, 1f)] private float _burnOutRatio = 0.7f;
        [Header("약하게 탈 때(x) → 가장 크게 탈 때(y)")]
        [SerializeField] private Vector2 _igniteShake = new Vector2(0.06f, 0.2f);
        [SerializeField] private Vector2 _igniteFlashAlpha = new Vector2(0.01f, 0.05f);
        [SerializeField] private Vector2 _igniteHitstopSeconds = new Vector2(0.03f, 0.08f);
        [SerializeField] private Vector2 _igniteSparkCount = new Vector2(16f, 60f);
        [SerializeField] private Vector2 _burningShake = new Vector2(0f, 0.025f);
        [SerializeField] private Vector2 _emberCount = new Vector2(1f, 4f);
        [SerializeField, Min(0.02f)] private float _emberGapSeconds = 0.08f;
        [SerializeField] private float _emberSpeed = 1.8f;
        [SerializeField] private Color _emberColor = new Color(1f, 0.55f, 0.1f);
        [Header("소리")]
        [SerializeField] private SfxData _igniteSfx;
        [SerializeField] private SfxData _burningSfx;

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
            PutOut();
        }

        protected override void Subscribe()
        {
            _bestGold = _state.BestRollGold;
            _payoutEvents.OnPayoutStarted += BurnOut;
            PutOut();
        }

        protected override void Unsubscribe()
        {
            _payoutEvents.OnPayoutStarted -= BurnOut;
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
            if (!_isBurning)
            {
                Ignite();
            }

            MoveHeat(heat, HeatSeconds);
            FlareUp();
        }

        private void Ignite()
        {
            _isBurning = true;
            _flameImage.enabled = true;
            _secondsToNextEmber = 0f;
            _sfxPlayer.PlaySfx(_igniteSfx);
            _sfxLoopPlayer.PlaySfxLoop(_burningSfx);
            _gameFeel.Hitstop(PickByHeat(_igniteHitstopSeconds, _targetHeat));
            OnIgnited?.Invoke();
        }

        private void FlareUp()
        {
            _gameFeel.AddScreenShake(PickByHeat(_igniteShake, _targetHeat));
            _gameFeel.FlashScreen(_emberColor, PickByHeat(_igniteFlashAlpha, _targetHeat));
            EmitEmbers(Mathf.RoundToInt(PickByHeat(_igniteSparkCount, _targetHeat)));
            _flareTween?.Kill();
            _flare = _flareHeight;
            _flareTween = DOTween.To(() => _flare, flare => _flare = flare, 0f, FlareSeconds).SetEase(Ease.OutQuad);
        }

        private void MoveHeat(float heat, float seconds)
        {
            _heatTween?.Kill();
            _heatTween = DOTween.To(() => _shownHeat, shownHeat => _shownHeat = shownHeat, heat, seconds);
        }

        private void BurnOut(Payout payout)
        {
            if (!_isBurning)
            {
                return;
            }

            MoveHeat(0f, payout.Seconds * _burnOutRatio);
            _heatTween.OnComplete(PutOut);
        }

        private void PutOut()
        {
            _heatTween?.Kill();
            _flareTween?.Kill();
            _targetHeat = 0f;
            _shownHeat = 0f;
            _flare = 0f;
            _flameImage.enabled = false;
            // 흔들기 소리와 같은 자리를 쓰므로 내가 낸 소리일 때만 멈춘다.
            if (_isBurning)
            {
                _isBurning = false;
                _sfxLoopPlayer.StopSfxLoop();
            }
        }

        private void Update()
        {
            if (!_isBurning)
            {
                return;
            }

            _flameImage.color = new Color(1f, 1f, 1f, Mathf.Clamp01((_shownHeat * MaxRestingFlame) + _flare));
            _sfxLoopPlayer.ShapeSfxLoop(new SfxShape(Mathf.Sqrt(_shownHeat), 1f));
            _secondsToNextEmber -= Time.deltaTime;
            if (_secondsToNextEmber > 0f)
            {
                return;
            }

            _secondsToNextEmber = _emberGapSeconds;
            EmitEmbers(Mathf.RoundToInt(PickByHeat(_emberCount, _shownHeat)));
            _gameFeel.AddScreenShake(PickByHeat(_burningShake, _shownHeat));
        }

        // 불씨는 전광판 아랫변을 따라 여기저기서 튄다.
        private void EmitEmbers(int count)
        {
            Rect flameRect = _flameImage.rectTransform.rect;
            for (int emberIndex = 0; emberIndex < count; emberIndex++)
            {
                var localPosition = new Vector3(Random.Range(flameRect.xMin, flameRect.xMax), Random.Range(flameRect.yMin, flameRect.center.y), 0f);
                _particleBurstSpawner.Burst(_flameImage.rectTransform.TransformPoint(localPosition), _emberColor, 1, _emberSpeed);
            }
        }

        private void OnDestroy()
        {
            _heatTween?.Kill();
            _flareTween?.Kill();
        }
    }
}
