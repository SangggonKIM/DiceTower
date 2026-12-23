using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 14절 엔딩: 통 안 주사위 자리에서 폭죽이 하나씩 솟아 희귀도 색으로 터지고(Epic 이상은 두 배),
    // 다 쏘면 GAME CLEAR! 배너와 함께 화면 곳곳에 대형 폭죽이 터진다. 값은 프로토타입 startEnding을 월드 유닛으로 옮긴 것.
    public sealed class EndingFireworks : ViewBase, IEndingFireworks
    {
        private const string ClearBannerText = "GAME CLEAR!";
        private const float BigRarityBurstFactor = 2f;

        [SerializeField] private int _maxRocketCount = 150;
        [SerializeField] private float _launchStartSeconds = 0.3f;
        [SerializeField] private float _maxLaunchGapSeconds = 0.09f;
        [SerializeField] private float _totalLaunchSeconds = 4.5f;
        [SerializeField] private float _apexSideSpread = 0.84f;
        [SerializeField] private float _apexRiseMin = 2.5f;
        [SerializeField] private float _apexRiseMax = 5.5f;
        [SerializeField] private float _apexMaxY = 4.6f;
        [SerializeField] private float _rocketBurstBudget = 3500f;
        [SerializeField] private int _rocketBurstMin = 14;
        [SerializeField] private int _rocketBurstMax = 60;
        [SerializeField] private float _finaleDelaySeconds = 0.4f;
        [SerializeField] private int _finaleBurstCount = 10;
        [SerializeField] private float _finaleBurstGapSeconds = 0.18f;
        [SerializeField] private int _finaleParticleCount = 90;
        [SerializeField] private float _finaleParticleMaxSpeed = 2.76f;
        [SerializeField] private Rect _finaleArea = new Rect(-7.68f, -0.84f, 15.36f, 5.04f);
        [SerializeField] private float _finaleScreenShake = 0.12f;
        [SerializeField] private float _finaleFlashAlpha = 0.6f;
        [SerializeField] private float _panelDelayAfterFinaleSeconds = 0.6f;

        [SerializeField]
        private Color[] _fireworkColors =
        {
            new Color(0f, 0.94f, 1f),
            new Color(1f, 0.17f, 0.84f),
            new Color(1f, 0.9f, 0f),
            new Color(0.22f, 1f, 0.08f),
            Color.white,
            new Color(1f, 0.54f, 0.17f),
        };

        private readonly List<int> _launchOrder = new List<int>();
        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IFireworkLauncher _fireworkLauncher;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IGameFeel _gameFeel;
        private IScreenBanner _screenBanner;
        private IReadOnlyList<DiceRow> _lineup = new List<DiceRow>();
        private Sequence _showSequence;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubPoses poses,
            IFireworkLauncher fireworkLauncher,
            IParticleBurstSpawner particleBurstSpawner,
            IGameFeel gameFeel,
            IScreenBanner screenBanner)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _fireworkLauncher = fireworkLauncher;
            _particleBurstSpawner = particleBurstSpawner;
            _gameFeel = gameFeel;
            _screenBanner = screenBanner;
            CompleteBinding();
        }

        public float PlayEndingFireworks()
        {
            PickLaunchOrder();
            int rocketCount = _launchOrder.Count;
            float launchGap = Mathf.Min(_maxLaunchGapSeconds, _totalLaunchSeconds / Mathf.Max(1, rocketCount));
            int burstCount = Mathf.Clamp(Mathf.RoundToInt(_rocketBurstBudget / Mathf.Max(1, rocketCount)), _rocketBurstMin, _rocketBurstMax);

            _showSequence?.Kill();
            _showSequence = DOTween.Sequence();
            for (int order = 0; order < rocketCount; order++)
            {
                int dieIndex = _launchOrder[order];
                _showSequence.InsertCallback(_launchStartSeconds + (order * launchGap), () => LaunchFromDie(dieIndex, burstCount));
            }

            float finaleStartSeconds = _launchStartSeconds + (rocketCount * launchGap) + _finaleDelaySeconds;
            _showSequence.InsertCallback(finaleStartSeconds, StartFinale);
            for (int burstIndex = 0; burstIndex < _finaleBurstCount; burstIndex++)
            {
                Color color = _fireworkColors[burstIndex % _fireworkColors.Length];
                _showSequence.InsertCallback(finaleStartSeconds + (burstIndex * _finaleBurstGapSeconds), () => BurstOnScreen(color));
            }

            return finaleStartSeconds + (_finaleBurstCount * _finaleBurstGapSeconds) + _panelDelayAfterFinaleSeconds;
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDiceLineupChanged += KeepLineup;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDiceLineupChanged -= KeepLineup;
        }

        private static bool IsBigRarity(DiceRow dice)
        {
            return dice.Rarity == Rarities.Epic || dice.Rarity == Rarities.Legendary;
        }

        private void KeepLineup(IReadOnlyList<DiceRow> lineup)
        {
            _lineup = lineup;
        }

        // 주사위가 많으면 무작위로 골라 발사 수를 제한한다(WebGL 파티클 부담).
        private void PickLaunchOrder()
        {
            _launchOrder.Clear();
            for (int dieIndex = 0; dieIndex < _lineup.Count; dieIndex++)
            {
                _launchOrder.Add(dieIndex);
            }

            for (int dieIndex = _launchOrder.Count - 1; dieIndex > 0; dieIndex--)
            {
                int swapIndex = Random.Range(0, dieIndex + 1);
                (_launchOrder[dieIndex], _launchOrder[swapIndex]) = (_launchOrder[swapIndex], _launchOrder[dieIndex]);
            }

            if (_launchOrder.Count > _maxRocketCount)
            {
                _launchOrder.RemoveRange(_maxRocketCount, _launchOrder.Count - _maxRocketCount);
            }
        }

        private void LaunchFromDie(int dieIndex, int burstCount)
        {
            if (dieIndex >= _lineup.Count)
            {
                return;
            }

            DiceRow dice = _lineup[dieIndex];
            Vector2 from = _poses.GetDiePose(dieIndex).Position;
            var apex = new Vector2(
                from.x + Random.Range(-_apexSideSpread, _apexSideSpread),
                Mathf.Min(from.y + Random.Range(_apexRiseMin, _apexRiseMax), _apexMaxY));
            int rocketBurstCount = IsBigRarity(dice) ? Mathf.RoundToInt(burstCount * BigRarityBurstFactor) : burstCount;
            _fireworkLauncher.Launch(from, apex, PickDiceColor(dice), rocketBurstCount);
        }

        // Common 주사위는 흰색이라 폭죽 색을 무작위로 섞는다.
        private Color PickDiceColor(DiceRow dice)
        {
            if (dice.Rarity != Rarities.Common && ColorUtility.TryParseHtmlString(dice.Color, out Color diceColor))
            {
                return diceColor;
            }

            return _fireworkColors[Random.Range(0, _fireworkColors.Length)];
        }

        private void StartFinale()
        {
            _screenBanner.ShowBanner(ClearBannerText, Color.white);
            _gameFeel.FlashScreen(Color.white, _finaleFlashAlpha);
            _gameFeel.AddScreenShake(_finaleScreenShake);
        }

        private void BurstOnScreen(Color color)
        {
            var position = new Vector2(
                Random.Range(_finaleArea.xMin, _finaleArea.xMax),
                Random.Range(_finaleArea.yMin, _finaleArea.yMax));
            _particleBurstSpawner.Burst(position, color, _finaleParticleCount, _finaleParticleMaxSpeed);
        }

        private void OnDestroy()
        {
            _showSequence?.Kill();
        }
    }
}
