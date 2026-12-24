using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 14절 엔딩: 통 안 주사위가 맨 위 칸부터 아래 칸까지 층별로 터져 사라지며 그 자리에서 폭죽이 솟아 희귀도 색으로 터지고(Epic 이상은 두 배),
    // 다 쏘면 GAME CLEAR! 배너와 함께 화면 곳곳에 대형 폭죽이 터진다. 값은 프로토타입 startEnding을 월드 유닛으로 옮긴 것.
    public sealed class EndingFireworks : ViewBase, IEndingFireworks
    {
        private const string ClearBannerText = "GAME CLEAR!";
        private const float BigRarityBurstFactor = 2f;

        [SerializeField] private int _maxRocketCount = 150;
        [SerializeField] private float _launchStartSeconds = 0.3f;
        [SerializeField] private float _maxLaunchGapSeconds = 0.09f;
        [SerializeField] private float _totalLaunchSeconds = 4.5f;
        [SerializeField] private float _launchJitterSeconds = 0.12f;
        [SerializeField] private int _popParticleCount = 5;
        [SerializeField] private float _popParticleMaxSpeed = 1.2f;
        [SerializeField] private float _restoreSeconds = 0.6f;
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
        [SerializeField] private Color _clearBannerColor = new Color(0.55f, 0.15f, 0.17f);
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
        private readonly List<int> _launchedDice = new List<int>();
        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IDieVisibility _dieVisibility;
        private IFireworkLauncher _fireworkLauncher;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IGameFeel _gameFeel;
        private IScreenBanner _screenBanner;
        private IReadOnlyList<DiceRow> _lineup = new List<DiceRow>();
        private Sequence _showSequence;
        private Sequence _restoreSequence;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubPoses poses,
            IDieVisibility dieVisibility,
            IFireworkLauncher fireworkLauncher,
            IParticleBurstSpawner particleBurstSpawner,
            IGameFeel gameFeel,
            IScreenBanner screenBanner)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _dieVisibility = dieVisibility;
            _fireworkLauncher = fireworkLauncher;
            _particleBurstSpawner = particleBurstSpawner;
            _gameFeel = gameFeel;
            _screenBanner = screenBanner;
            CompleteBinding();
        }

        public float PlayEndingFireworks()
        {
            SortDiceTopToBottom();
            int dieCount = _launchOrder.Count;
            int rocketCount = Mathf.Min(dieCount, _maxRocketCount);
            int burstCount = Mathf.Clamp(Mathf.RoundToInt(_rocketBurstBudget / Mathf.Max(1, rocketCount)), _rocketBurstMin, _rocketBurstMax);
            float launchSpanSeconds = Mathf.Min(_totalLaunchSeconds, dieCount * _maxLaunchGapSeconds);

            _restoreSequence?.Kill();
            _showSequence?.Kill();
            _launchedDice.Clear();
            _showSequence = DOTween.Sequence();
            for (int order = 0; order < dieCount; order++)
            {
                int dieIndex = _launchOrder[order];
                bool hasRocket = IsRocketTurn(order, dieCount, rocketCount);
                float launchSeconds = _launchStartSeconds + (MeasureDepthFromTop(dieIndex) * launchSpanSeconds) + Random.Range(0f, _launchJitterSeconds);
                _showSequence.InsertCallback(launchSeconds, () => BurstDie(dieIndex, hasRocket, burstCount));
            }

            float finaleStartSeconds = _launchStartSeconds + launchSpanSeconds + _launchJitterSeconds + _finaleDelaySeconds;
            _showSequence.InsertCallback(finaleStartSeconds, StartFinale);
            for (int burstIndex = 0; burstIndex < _finaleBurstCount; burstIndex++)
            {
                Color color = _fireworkColors[burstIndex % _fireworkColors.Length];
                _showSequence.InsertCallback(finaleStartSeconds + (burstIndex * _finaleBurstGapSeconds), () => BurstOnScreen(color));
            }

            return finaleStartSeconds + (_finaleBurstCount * _finaleBurstGapSeconds) + _panelDelayAfterFinaleSeconds;
        }

        // 터진 주사위는 아래 칸부터 다시 채운다(터진 순서의 반대).
        public void RestoreLaunchedDice()
        {
            _showSequence?.Kill();
            _restoreSequence?.Kill();
            _restoreSequence = DOTween.Sequence();
            int launchedCount = _launchedDice.Count;
            for (int order = 0; order < launchedCount; order++)
            {
                int dieIndex = _launchedDice[launchedCount - 1 - order];
                _restoreSequence.InsertCallback(order * _restoreSeconds / launchedCount, () => _dieVisibility.ShowDie(dieIndex));
            }

            _launchedDice.Clear();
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

        // 로켓 수를 제한해야 하면(WebGL 파티클 부담) 위에서 아래까지 고르게 나눠 쏘고, 나머지 주사위는 작게 터지기만 한다.
        private static bool IsRocketTurn(int order, int dieCount, int rocketCount)
        {
            return (order * rocketCount / dieCount) != ((order + 1) * rocketCount / dieCount);
        }

        private void SortDiceTopToBottom()
        {
            _launchOrder.Clear();
            int dieCount = Mathf.Min(_lineup.Count, _poses.DieCount);
            for (int dieIndex = 0; dieIndex < dieCount; dieIndex++)
            {
                _launchOrder.Add(dieIndex);
            }

            _launchOrder.Sort((upper, lower) => _poses.GetDiePose(lower).Position.y.CompareTo(_poses.GetDiePose(upper).Position.y));
        }

        // 맨 위 주사위 0, 맨 아래 주사위 1. 높이가 비슷한 주사위는 같은 층으로 함께 터진다.
        private float MeasureDepthFromTop(int dieIndex)
        {
            float topY = _poses.GetDiePose(_launchOrder[0]).Position.y;
            float bottomY = _poses.GetDiePose(_launchOrder[_launchOrder.Count - 1]).Position.y;
            float height = topY - bottomY;
            return height <= Mathf.Epsilon ? 0f : (topY - _poses.GetDiePose(dieIndex).Position.y) / height;
        }

        private void BurstDie(int dieIndex, bool hasRocket, int burstCount)
        {
            if (dieIndex >= _lineup.Count || dieIndex >= _poses.DieCount)
            {
                return;
            }

            DiceRow dice = _lineup[dieIndex];
            Vector2 from = _poses.GetDiePose(dieIndex).Position;
            Color color = PickDiceColor(dice);
            _dieVisibility.HideDie(dieIndex);
            _launchedDice.Add(dieIndex);
            _particleBurstSpawner.Burst(from, color, _popParticleCount, _popParticleMaxSpeed);
            if (!hasRocket)
            {
                return;
            }

            var apex = new Vector2(
                from.x + Random.Range(-_apexSideSpread, _apexSideSpread),
                Mathf.Min(from.y + Random.Range(_apexRiseMin, _apexRiseMax), _apexMaxY));
            int rocketBurstCount = IsBigRarity(dice) ? Mathf.RoundToInt(burstCount * BigRarityBurstFactor) : burstCount;
            _fireworkLauncher.Launch(from, apex, color, rocketBurstCount);
        }

        // Common 주사위는 흰색이라 폭죽 색을 무작위로 섞는다.
        private Color PickDiceColor(DiceRow dice)
        {
            if (dice.Rarity == Rarities.Legendary)
            {
                return PrismPalette.PickRandom();
            }

            if (dice.Rarity != Rarities.Common && ColorUtility.TryParseHtmlString(dice.Color, out Color diceColor))
            {
                return diceColor;
            }

            return _fireworkColors[Random.Range(0, _fireworkColors.Length)];
        }

        private void StartFinale()
        {
            _screenBanner.ShowBanner(ClearBannerText, _clearBannerColor);
            _gameFeel.FlashScreen(Color.white, _finaleFlashAlpha);
            _gameFeel.AddScreenShake(_finaleScreenShake);
        }

        private void BurstOnScreen(Color color)
        {
            var position = new Vector2(
                Random.Range(_finaleArea.xMin, _finaleArea.xMax),
                Random.Range(_finaleArea.yMin, _finaleArea.yMax));
            _fireworkLauncher.Explode(position, color, _finaleParticleCount, _finaleParticleMaxSpeed);
        }

        private void OnDestroy()
        {
            _showSequence?.Kill();
            _restoreSequence?.Kill();
        }
    }
}
