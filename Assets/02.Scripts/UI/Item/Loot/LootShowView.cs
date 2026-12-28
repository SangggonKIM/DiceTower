using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 획득 카드 앞의 상자 뽑기 연출. 상자가 떨어지고 → 뚜껑이 터지며 빛줄기와 코인이 솟고 → 릴이 멈춘 자리에서 카드가 펼쳐진다.
    // 배속·히트스톱과 무관한 실제 시간으로 흐르고, 화면을 누르면 바로 카드로 넘어간다.
    public sealed class LootShowView : MonoBehaviour
    {
        private const int CenterReel = 1;
        private const float CabinetPopScale = 0.8f;
        private const float CabinetPopSeconds = 0.14f;
        private const float BeamRiseSeconds = 0.1f;
        private const float FlashSeconds = 0.16f;
        private const float LightFadeSeconds = 0.35f;
        private const float RattleFadeSeconds = 0.03f;

        [SerializeField] private RectTransform _cabinet;
        [SerializeField] private RectTransform _window;
        [SerializeField] private RectTransform _chestMouth;
        [SerializeField] private LootChestView _chest;
        [Tooltip("왼쪽, 가운데, 오른쪽 순서.")]
        [SerializeField] private LootReelView[] _reels;
        [SerializeField] private LootCoinFountain _coins;
        [SerializeField] private LootLampsView _lamps;
        [SerializeField] private Image _flash;
        [SerializeField] private CanvasGroup _goldLight;
        [SerializeField] private ClickArea _skipArea;

        [Header("세기")]
        [Tooltip("당첨이 아닌 빛줄기가 가운데에서 벌어지는 거리(px).")]
        [SerializeField] private float _sideReelDistance = 340f;
        [SerializeField, Min(0)] private int _burstCoins = 26;
        [SerializeField, Min(0)] private int _streamCoins = 7;
        [SerializeField, Min(0.02f)] private float _streamIntervalSeconds = 0.12f;
        [SerializeField, Min(0)] private int _revealCoins = 20;
        [SerializeField, Range(0f, 1f)] private float _flashAlpha = 0.85f;
        [SerializeField, Range(0f, 1f)] private float _restingLightAlpha = 0.25f;
        [SerializeField] private float _landShake = 8f;
        [SerializeField] private float _burstShake = 22f;
        [SerializeField] private float _shakeSeconds = 0.22f;

        [Header("소리")]
        [SerializeField] private SfxData _chestLandSfx;
        [SerializeField] private SfxData _rattleSfx;
        [SerializeField] private SfxData _burstSfx;
        [SerializeField] private SfxData _coinSfx;
        [SerializeField] private PitchLadderData _coinLadder;
        [SerializeField] private SfxData _reelTickSfx;
        [SerializeField] private SfxData _reelStopSfx;
        [SerializeField] private SfxData _revealSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private ISfxPlayer _sfxPlayer;
        private IBgmDucker _bgmDucker;
        private Sequence _sequence;
        private Vector2 _cabinetRestPosition;
        private Action _onRevealed;
        private Action _onSettled;
        private bool _keepsChest;

        // 카드가 펼쳐지기 전까지 true.
        public bool IsDrawing { get; private set; }

        public void Construct(ISfxPlayer sfxPlayer, IBgmDucker bgmDucker)
        {
            _sfxPlayer = sfxPlayer;
            _bgmDucker = bgmDucker;
            _cabinetRestPosition = _cabinet.anchoredPosition;
            _skipArea.OnClicked += SkipToReveal;
        }

        // onRevealed: 릴이 멈춰 카드를 펼칠 때. onSettled: 카드를 눌러도 될 때.
        public void Play(LootDraw draw, Action onRevealed, Action onSettled)
        {
            Stop();
            IsDrawing = true;
            _keepsChest = draw.KeepsChest;
            _onRevealed = onRevealed;
            _onSettled = onSettled;
            ShowBeforeDraw();
            float revealTime = PrepareReels(draw, out List<LootReelView> stoppingReels);

            ItemDrawTimings timings = _syncTimings.ItemDraw;
            _sequence = DOTween.Sequence().SetUpdate(true);
            InsertChest(timings);
            InsertBurst(timings.BurstSeconds);
            InsertReels(timings, stoppingReels);
            InsertCoinStream(timings.BurstSeconds, revealTime);
            _sequence.InsertCallback(revealTime, Reveal);
        }

        // 창이 닫혀 볼 수 없게 되면 남은 연출과 소리를 끊는다.
        public void Stop()
        {
            KillSequence();
            IsDrawing = false;
            _skipArea.gameObject.SetActive(false);
        }

        private void ShowBeforeDraw()
        {
            _skipArea.gameObject.SetActive(true);
            _chest.ShowClosed();
            _coins.Clear();
            _lamps.Rest();
            _flash.enabled = false;
            _goldLight.alpha = 0f;
        }

        private float PrepareReels(LootDraw draw, out List<LootReelView> stoppingReels)
        {
            stoppingReels = new List<LootReelView>(draw.StopIcons.Count);
            Vector2 mouth = _window.InverseTransformPoint(_chestMouth.position);
            var stops = new List<Vector2>(draw.StopIcons.Count);
            Vector2 middle = Vector2.zero;
            foreach (RectTransform place in draw.StopPlaces)
            {
                Vector2 stop = _window.InverseTransformPoint(place.TransformPoint(place.rect.center));
                stops.Add(stop);
                middle += stop / draw.StopPlaces.Count;
            }

            for (int reelIndex = 0; reelIndex < _reels.Length; reelIndex++)
            {
                int choice = FindChoiceOfReel(reelIndex, stops.Count);
                if (choice >= 0)
                {
                    _reels[reelIndex].Prepare(mouth, stops[choice], draw.PassingIcons, draw.StopIcons[choice]);
                    stoppingReels.Add(_reels[reelIndex]);
                    continue;
                }

                Vector2 aside = middle + (Vector2.right * (_sideReelDistance * (reelIndex - CenterReel)));
                _reels[reelIndex].Prepare(mouth, aside, draw.PassingIcons, null);
            }

            ItemDrawTimings timings = _syncTimings.ItemDraw;
            return timings.BurstSeconds + timings.ReelSeconds + (timings.NextReelSeconds * (stoppingReels.Count - 1));
        }

        // 하나면 가운데 릴, 둘이면 양쪽 릴이 당첨이다. 당첨이 아니면 -1.
        private static int FindChoiceOfReel(int reelIndex, int choiceCount)
        {
            if (choiceCount == 1)
            {
                return reelIndex == CenterReel ? 0 : -1;
            }

            return reelIndex == CenterReel ? -1 : reelIndex / 2;
        }

        private void InsertChest(ItemDrawTimings timings)
        {
            float landTime = timings.ChestLandSeconds;
            _cabinet.localScale = Vector3.one * CabinetPopScale;
            _sequence.Insert(0f, _cabinet.DOScale(1f, CabinetPopSeconds).SetEase(Ease.OutBack));
            _sequence.Insert(0f, _chest.CreateDropTween(landTime));
            _sequence.InsertSfx(landTime, _sfxPlayer, _chestLandSfx);
            _sequence.Insert(landTime, _chest.CreateSquashTween());
            _sequence.Insert(landTime, CreateShakeTween(_landShake));
            _sequence.InsertCallback(landTime, () => _sfxPlayer.PlaySfx(_rattleSfx));
            _sequence.Insert(landTime, _chest.CreateRattleTween(timings.BurstSeconds - landTime));
        }

        private void InsertBurst(float burstTime)
        {
            _sequence.InsertSfx(burstTime, _sfxPlayer, _burstSfx);
            _sequence.InsertCallback(burstTime, () =>
            {
                _sfxPlayer.StopSfx(_rattleSfx, RattleFadeSeconds);
                _bgmDucker.DuckBgm();
                _lamps.Spin();
                _coins.Burst(_burstCoins);
            });
            _sequence.Insert(burstTime, _chest.CreateBurstTween());
            _sequence.Insert(burstTime, CreateFlashTween());
            _sequence.Insert(burstTime, CreateShakeTween(_burstShake));
            _sequence.Insert(burstTime, _goldLight.DOFade(1f, BeamRiseSeconds));
            foreach (LootReelView reel in _reels)
            {
                _sequence.Insert(burstTime, reel.CreateBeamRiseTween(BeamRiseSeconds));
            }
        }

        private void InsertReels(ItemDrawTimings timings, List<LootReelView> stoppingReels)
        {
            foreach (LootReelView reel in _reels)
            {
                bool isStopping = stoppingReels.Contains(reel);
                int stopOrder = isStopping ? stoppingReels.IndexOf(reel) : stoppingReels.Count - 1;
                float spinSeconds = timings.ReelSeconds + (timings.NextReelSeconds * stopOrder);
                bool isLastToStop = reel == stoppingReels[stoppingReels.Count - 1];
                Action<float> tick = isLastToStop ? progress => _sfxPlayer.PlaySfx(_reelTickSfx, timings.ShapeTickAt(progress)) : null;
                _sequence.Insert(timings.BurstSeconds, reel.CreateSpinTween(spinSeconds, tick));
                if (isStopping && !isLastToStop)
                {
                    _sequence.InsertSfx(timings.BurstSeconds + spinSeconds, _sfxPlayer, _reelStopSfx);
                }
            }
        }

        private void InsertCoinStream(float burstTime, float revealTime)
        {
            int step = 0;
            for (float time = burstTime; time < revealTime; time += _streamIntervalSeconds)
            {
                SfxShape shape = _coinLadder.ShapeAtStep(step++);
                _sequence.InsertCallback(time, () =>
                {
                    _coins.Burst(_streamCoins);
                    _sfxPlayer.PlaySfx(_coinSfx, shape);
                });
            }
        }

        private void SkipToReveal()
        {
            if (!IsDrawing)
            {
                return;
            }

            KillSequence();
            Reveal();
        }

        private void Reveal()
        {
            KillSequence();
            IsDrawing = false;
            _skipArea.gameObject.SetActive(false);
            foreach (LootReelView reel in _reels)
            {
                reel.Rest();
            }

            _chest.SettleOpen();
            _lamps.BlinkAll();
            _coins.Burst(_revealCoins);
            _bgmDucker.DuckBgm();
            _sfxPlayer.PlaySfxFromHit(_revealSfx);
            _goldLight.alpha = 1f;

            _sequence = DOTween.Sequence().SetUpdate(true)
                .Insert(0f, CreateFlashTween())
                .Insert(0f, CreateShakeTween(_burstShake))
                .Insert(0f, _goldLight.DOFade(_restingLightAlpha, LightFadeSeconds))
                .InsertCallback(_syncTimings.ItemDraw.SettleSeconds, () => _onSettled());
            if (!_keepsChest)
            {
                _sequence.Insert(0f, _chest.CreateLeaveTween());
            }

            _onRevealed();
        }

        private Tween CreateFlashTween()
        {
            return ValueTween.Create(_flashAlpha, 0f, FlashSeconds, alpha =>
            {
                _flash.enabled = alpha > 0f;
                _flash.color = new Color(1f, 1f, 1f, alpha);
            });
        }

        private Tween CreateShakeTween(float strength)
        {
            return ValueTween.Create(1f, 0f, _shakeSeconds, remaining =>
                _cabinet.anchoredPosition = _cabinetRestPosition + (UnityEngine.Random.insideUnitCircle * (strength * remaining)));
        }

        private void KillSequence()
        {
            if (_sequence == null)
            {
                return;
            }

            _sequence.Kill();
            _sequence = null;
            _sfxPlayer.StopSfx(_rattleSfx, RattleFadeSeconds);
            _cabinet.localScale = Vector3.one;
            _cabinet.anchoredPosition = _cabinetRestPosition;
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
            _skipArea.OnClicked -= SkipToReveal;
        }
    }
}
