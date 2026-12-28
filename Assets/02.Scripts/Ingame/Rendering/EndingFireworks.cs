using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 14절 엔딩: 통 안 주사위가 맨 위 칸부터 아래 칸까지 층별로 터져 사라지며 그 자리에서 폭죽이 솟아 희귀도 색으로 터진다.
    // 다 쏘면 EndingFinale이 절정을 잇는다.
    public sealed class EndingFireworks : ViewBase, IEndingFireworks
    {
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
        [Tooltip("Epic 이상의 큰 폭죽 사이 간격. 후반에는 거의 모든 주사위가 Epic 이상이라 이보다 자주 터뜨리지 않는다.")]
        [SerializeField] private float _bigBurstGapSeconds = 0.28f;
        [SerializeField] private float _finaleDelaySeconds = 0.9f;
        [SerializeField] private FireworkPalette _palette;
        [SerializeField] private EndingFinale _finale;

        private readonly List<int> _launchOrder = new List<int>();
        private readonly List<int> _launchedDice = new List<int>();
        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IDieVisibility _dieVisibility;
        private IFireworkLauncher _fireworkLauncher;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IReadOnlyList<DiceRow> _lineup = new List<DiceRow>();
        private Sequence _showSequence;
        private Sequence _restoreSequence;
        private float _nextBigBurstTime;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubPoses poses,
            IDieVisibility dieVisibility,
            IFireworkLauncher fireworkLauncher,
            IParticleBurstSpawner particleBurstSpawner)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _dieVisibility = dieVisibility;
            _fireworkLauncher = fireworkLauncher;
            _particleBurstSpawner = particleBurstSpawner;
            CompleteBinding();
        }

        public EndingFireworkTimes PlayEndingFireworks()
        {
            SortDiceTopToBottom();
            int dieCount = _launchOrder.Count;
            int rocketCount = Mathf.Min(dieCount, _maxRocketCount);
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
                _showSequence.InsertCallback(launchSeconds, () => BurstDie(dieIndex, hasRocket));
            }

            float finaleStartSeconds = _launchStartSeconds + launchSpanSeconds + _launchJitterSeconds + _finaleDelaySeconds;
            float finaleSeconds = _finale.Play(finaleStartSeconds);
            return new EndingFireworkTimes(finaleStartSeconds, finaleStartSeconds + finaleSeconds);
        }

        // 터진 주사위는 아래 칸부터 다시 채운다(터진 순서의 반대).
        public void RestoreLaunchedDice()
        {
            _finale.Stop();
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

        private void BurstDie(int dieIndex, bool hasRocket)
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
            _fireworkLauncher.Launch(from, apex, color, PickSize(dice));
        }

        private FireworkSize PickSize(DiceRow dice)
        {
            if (!IsBigRarity(dice) || Time.time < _nextBigBurstTime)
            {
                return FireworkSize.Small;
            }

            _nextBigBurstTime = Time.time + _bigBurstGapSeconds;
            return FireworkSize.Big;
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

            return _palette.PickRandom();
        }

        private void OnDestroy()
        {
            _showSequence?.Kill();
            _restoreSequence?.Kill();
        }
    }
}
