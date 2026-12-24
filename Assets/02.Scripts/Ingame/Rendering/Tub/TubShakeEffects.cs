using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 통이 부딪히는 순간마다 붙는 연출: 뚜껑이 닫힐 때, 스윙 끝에서 주사위가 유리벽을 때릴 때, 던진 통이 내려앉을 때.
    public sealed class TubShakeEffects : ViewBase
    {
        private const int LeftIndex = 0;
        private const int RightIndex = 1;

        [Header("왼쪽, 오른쪽 순서")]
        [SerializeField] private OneShotSpriteFlipbook[] _lidDusts;
        [SerializeField] private OneShotSpriteFlipbook[] _floorDusts;
        [SerializeField] private OneShotSpriteFlipbook[] _motionLines;
        [SerializeField] private OneShotSpriteFlipbook[] _wallHits;

        [Header("뚜껑이 닫힐 때")]
        [SerializeField] private float _closeShake = 0.07f;

        [Header("스윙 끝 (약함 → 셈)")]
        [SerializeField] private SfxData _swingSfx;
        [SerializeField] private SfxIntensityData _swingIntensity;
        [SerializeField] private float _weakTurnShake = 0.02f;
        [SerializeField] private float _strongTurnShake = 0.075f;
        [SerializeField] private int _weakSparkCount = 3;
        [SerializeField] private int _strongSparkCount = 12;
        [SerializeField] private float _sparkSpeed = 4.2f;
        [SerializeField] private Color _weakSparkColor = new Color(0.87f, 0.91f, 1f);
        [SerializeField] private Color _strongSparkColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private float _wallHitHeightSpread = 0.9f;
        [SerializeField] private Transform _lidRattle;
        [SerializeField] private float _rattleHeight = 0.09f;
        [SerializeField] private float _rattleSeconds = 0.09f;

        [Header("던진 통이 내려앉을 때")]
        [SerializeField] private SfxData _tossLandSfx;
        [SerializeField] private float _tossShake = 0.09f;

        private ITubLidEvents _lidEvents;
        private ITubSwing _tubSwing;
        private ISfxPlayer _sfxPlayer;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;
        private float[] _wallHitRestHeights;

        public void Construct(ITubLidEvents lidEvents, ITubSwing tubSwing, ISfxPlayer sfxPlayer, IGameFeel gameFeel, IParticleBurstSpawner particleBurstSpawner)
        {
            _lidEvents = lidEvents;
            _tubSwing = tubSwing;
            _sfxPlayer = sfxPlayer;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            _wallHitRestHeights = new[] { _wallHits[LeftIndex].transform.localPosition.y, _wallHits[RightIndex].transform.localPosition.y };
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _lidEvents.OnLidClosed += PlayLidClose;
            _tubSwing.OnSwingTurned += PlaySwingTurn;
            _tubSwing.OnTossLanded += PlayTossLanding;
        }

        protected override void Unsubscribe()
        {
            _lidEvents.OnLidClosed -= PlayLidClose;
            _tubSwing.OnSwingTurned -= PlaySwingTurn;
            _tubSwing.OnTossLanded -= PlayTossLanding;
            _lidRattle.DOKill(true);
        }

        private void PlayLidClose()
        {
            _gameFeel.AddScreenShake(_closeShake);
            PlayAll(_lidDusts);
        }

        private void PlayTossLanding()
        {
            _sfxPlayer.PlaySfxFromHit(_tossLandSfx);
            _gameFeel.AddScreenShake(_tossShake);
            PlayAll(_floorDusts);
        }

        private void PlaySwingTurn(TubSwingTurn turn)
        {
            int hitIndex = turn.Side < 0 ? LeftIndex : RightIndex;
            _sfxPlayer.PlaySfx(_swingSfx, _swingIntensity.ShapeAtIntensity(turn.Strength), SfxSpan.From(SfxData.HitSecondsOf(_swingSfx)));
            _gameFeel.AddScreenShake(Mathf.Lerp(_weakTurnShake, _strongTurnShake, turn.Strength));
            PlayWallHit(hitIndex, turn.Strength);
            RattleLid(turn.Strength);
            // 움직인 자취라서 통이 떠난 반대쪽에 그린다.
            _motionLines[hitIndex == LeftIndex ? RightIndex : LeftIndex].Play();
        }

        private void PlayWallHit(int sideIndex, float strength)
        {
            Transform wallHit = _wallHits[sideIndex].transform;
            Vector3 position = wallHit.localPosition;
            position.y = _wallHitRestHeights[sideIndex] + Random.Range(-_wallHitHeightSpread, _wallHitHeightSpread);
            wallHit.localPosition = position;
            _wallHits[sideIndex].Play();
            int sparkCount = Mathf.RoundToInt(Mathf.Lerp(_weakSparkCount, _strongSparkCount, strength));
            _particleBurstSpawner.Burst(wallHit.position, Color.Lerp(_weakSparkColor, _strongSparkColor, strength), sparkCount, _sparkSpeed);
        }

        private void RattleLid(float strength)
        {
            _lidRattle.DOKill(true);
            _lidRattle.DOLocalMoveY(_rattleHeight * strength, _rattleSeconds * 0.5f).SetLoops(2, LoopType.Yoyo).SetEase(Ease.OutQuad);
        }

        private static void PlayAll(OneShotSpriteFlipbook[] flipbooks)
        {
            foreach (OneShotSpriteFlipbook flipbook in flipbooks)
            {
                flipbook.Play();
            }
        }
    }
}
