using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 엔딩의 절정: 불이 꺼지고 불씨 하나가 천천히 오르다 → 거대한 한 발과 GAME CLEAR! → 점점 빨라지는 난사 → 세 발 동시.
    public sealed class EndingFinale : MonoBehaviour
    {
        private const string ClearBannerText = "GAME CLEAR!";
        private const float RestZoom = 1f;

        [SerializeField] private FireworkPalette _palette;
        [SerializeField] private SpriteRenderer _blackout;
        [SerializeField] private Color _clearBannerColor = new Color(0.55f, 0.15f, 0.17f);

        [Header("숨 고르기")]
        [SerializeField, Range(0f, 1f)] private float _lightsOutAlpha = 0.72f;
        [SerializeField] private float _lightsOutSeconds = 0.3f;
        [SerializeField] private float _giantLaunchSeconds = 0.45f;
        [Tooltip("FireworkBurstSpawner의 Giant가 솟는 시간과 같게 맞춘다.")]
        [SerializeField] private float _giantRiseSeconds = 1f;
        [SerializeField] private Color _giantColor = new Color(1f, 0.78f, 0.35f);
        [SerializeField] private Vector2 _giantFrom = new Vector2(0f, -4.8f);
        [SerializeField] private Vector2 _giantApex = new Vector2(0f, 1.4f);
        [SerializeField] private float _heldZoom = 1.12f;
        [SerializeField] private float _zoomInSeconds = 1.4f;
        [SerializeField] private float _maxRumble = 0.05f;
        [SerializeField] private float _rumbleGapSeconds = 0.06f;
        [SerializeField] private SfxData _lightsOutSfx;
        [Tooltip("타격(소리가 가장 높은 곳에서 끊기는 때)이 거대한 한 발이 터지는 순간에 온다.")]
        [SerializeField] private SfxData _giantRiseSfx;
        [Tooltip("낮출수록 솟는 소리가 길어진다.")]
        [SerializeField, Range(0.1f, 3f)] private float _giantRisePitch = 0.7f;

        [Header("난사 (거대한 한 발이 터진 때부터)")]
        [SerializeField, Range(0f, 1f)] private float _barrageDarkAlpha = 0.45f;
        [SerializeField] private float _barrageZoom = 1.03f;
        [SerializeField] private float _barrageDelaySeconds = 1f;
        [SerializeField] private int _barrageCount = 16;
        [SerializeField] private float _firstBarrageGapSeconds = 0.26f;
        [SerializeField] private float _lastBarrageGapSeconds = 0.09f;
        [SerializeField] private Rect _barrageArea = new Rect(1.2f, -1.6f, 6.8f, 5.4f);
        [SerializeField] private float _lastSalvoDelaySeconds = 0.3f;
        [SerializeField] private Vector2[] _lastSalvo = { new Vector2(-5.6f, 1.2f), new Vector2(0f, 2.2f), new Vector2(5.6f, 1.2f) };
        [SerializeField] private float _panelDelaySeconds = 1.3f;

        private IFireworkLauncher _fireworkLauncher;
        private IGameFeel _gameFeel;
        private ICameraKick _cameraKick;
        private IScreenBanner _screenBanner;
        private ISfxPlayer _sfxPlayer;
        private Sequence _finaleSequence;
        private bool _isWaitingForGiant;

        public void Construct(IFireworkLauncher fireworkLauncher, IGameFeel gameFeel, ICameraKick cameraKick, IScreenBanner screenBanner, ISfxPlayer sfxPlayer)
        {
            _fireworkLauncher = fireworkLauncher;
            _gameFeel = gameFeel;
            _cameraKick = cameraKick;
            _screenBanner = screenBanner;
            _sfxPlayer = sfxPlayer;
            _fireworkLauncher.OnBurst += RevealClearOnGiantBurst;
            _blackout.enabled = false;
        }

        // 시작한 뒤 통계 창을 띄울 때까지 걸리는 시간을 돌려준다.
        public float Play(float startDelaySeconds)
        {
            Stop();
            float burstSeconds = _giantLaunchSeconds + _giantRiseSeconds;
            _finaleSequence = DOTween.Sequence();
            _finaleSequence.InsertCallback(0f, TurnLightsOut);
            for (float rumbleSeconds = _giantLaunchSeconds; rumbleSeconds < burstSeconds; rumbleSeconds += _rumbleGapSeconds)
            {
                float strength = _maxRumble * (rumbleSeconds - _giantLaunchSeconds) / _giantRiseSeconds;
                _finaleSequence.InsertCallback(rumbleSeconds, () => _gameFeel.AddScreenShake(strength));
            }

            _finaleSequence.InsertCallback(_giantLaunchSeconds, LaunchGiant);
            _finaleSequence.InsertSfx(burstSeconds, _sfxPlayer, _giantRiseSfx, new SfxShape(1f, _giantRisePitch));
            float salvoSeconds = InsertBarrage(burstSeconds + _barrageDelaySeconds) + _lastSalvoDelaySeconds;
            _finaleSequence.InsertCallback(salvoSeconds, ExplodeLastSalvo);
            _finaleSequence.InsertCallback(salvoSeconds + _panelDelaySeconds, ReturnToRest);

            // 시퀀스의 SetDelay는 그때까지 넣은 것만 뒤로 민다.
            _finaleSequence.SetDelay(startDelaySeconds);
            return salvoSeconds + _panelDelaySeconds;
        }

        public void Stop()
        {
            _isWaitingForGiant = false;
            _finaleSequence?.Kill();
            _cameraKick.HoldZoom(RestZoom, _lightsOutSeconds);
            FadeBlackout(0f, _lightsOutSeconds);
        }

        private void TurnLightsOut()
        {
            _sfxPlayer.PlaySfx(_lightsOutSfx);
            FadeBlackout(_lightsOutAlpha, _lightsOutSeconds);
            _cameraKick.HoldZoom(_heldZoom, _zoomInSeconds);
        }

        private void LaunchGiant()
        {
            _isWaitingForGiant = true;
            _fireworkLauncher.Launch(_giantFrom, _giantApex, _giantColor, FireworkSize.Giant);
        }

        private void RevealClearOnGiantBurst(FireworkSize size)
        {
            if (!_isWaitingForGiant || size != FireworkSize.Giant)
            {
                return;
            }

            _isWaitingForGiant = false;
            _screenBanner.ShowBanner(ClearBannerText, _clearBannerColor);
            _cameraKick.HoldZoom(_barrageZoom, _lightsOutSeconds);
            FadeBlackout(_barrageDarkAlpha, _lightsOutSeconds);
        }

        // 좌우를 번갈아 터뜨리고 간격을 점점 좁힌다. 마지막 발의 시각을 돌려준다.
        private float InsertBarrage(float startSeconds)
        {
            float burstSeconds = startSeconds;
            for (int burstIndex = 0; burstIndex < _barrageCount; burstIndex++)
            {
                float side = burstIndex % 2 == 0 ? -1f : 1f;
                Color color = _palette.PickInOrder(burstIndex);
                _finaleSequence.InsertCallback(burstSeconds, () => _fireworkLauncher.Explode(PickBarragePosition(side), color, FireworkSize.Big));
                burstSeconds += Mathf.Lerp(_firstBarrageGapSeconds, _lastBarrageGapSeconds, burstIndex / (float)_barrageCount);
            }

            return burstSeconds;
        }

        private Vector2 PickBarragePosition(float side)
        {
            return new Vector2(side * Random.Range(_barrageArea.xMin, _barrageArea.xMax), Random.Range(_barrageArea.yMin, _barrageArea.yMax));
        }

        private void ExplodeLastSalvo()
        {
            for (int salvoIndex = 0; salvoIndex < _lastSalvo.Length; salvoIndex++)
            {
                Color color = salvoIndex == _lastSalvo.Length / 2 ? _giantColor : _palette.PickRandom();
                _fireworkLauncher.Explode(_lastSalvo[salvoIndex], color, FireworkSize.Giant);
            }
        }

        private void ReturnToRest()
        {
            _cameraKick.HoldZoom(RestZoom, _zoomInSeconds);
            FadeBlackout(0f, _zoomInSeconds);
        }

        private void FadeBlackout(float alpha, float seconds)
        {
            _blackout.enabled = true;
            _blackout.DOKill();
            _blackout.DOFade(alpha, seconds).OnComplete(() => _blackout.enabled = alpha > 0f);
        }

        private void OnDestroy()
        {
            _finaleSequence?.Kill();
            _blackout.DOKill();
            if (_fireworkLauncher != null)
            {
                _fireworkLauncher.OnBurst -= RevealClearOnGiantBurst;
            }
        }
    }
}
