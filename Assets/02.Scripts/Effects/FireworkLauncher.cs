using System.Collections.Generic;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 엔딩처럼 한꺼번에 수십 발을 쏘면 발사음은 간격이 찰 때마다 한 번만 낸다.
    public sealed class FireworkLauncher : MonoBehaviour, IFireworkLauncher
    {
        [SerializeField] private FireworkRocket _rocketPrefab;
        [SerializeField] private Transform _rocketRoot;
        [SerializeField] private float _burstMaxSpeed = 2.76f;
        [SerializeField] private SfxData _launchSfx;
        [SerializeField] private SfxData _burstSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private readonly Dictionary<FireworkRocket, BurstRequest> _burstByRocket = new Dictionary<FireworkRocket, BurstRequest>();
        private readonly Queue<LaunchRequest> _waitingLaunches = new Queue<LaunchRequest>();
        private ComponentPool<FireworkRocket> _rocketPool;
        private IParticleBurstSpawner _particleBurstSpawner;
        private ISfxPlayer _sfxPlayer;
        private float _nextLaunchSfxTime;

        private bool CanPlayLaunchSfx
        {
            get { return Time.unscaledTime >= _nextLaunchSfxTime; }
        }

        public void Construct(IParticleBurstSpawner particleBurstSpawner, ISfxPlayer sfxPlayer)
        {
            _particleBurstSpawner = particleBurstSpawner;
            _sfxPlayer = sfxPlayer;
        }

        public void Launch(Vector2 from, Vector2 apex, Color color, int burstCount)
        {
            if (CanPlayLaunchSfx)
            {
                _nextLaunchSfxTime = Time.unscaledTime + _syncTimings.Firework.PickLaunchGapSeconds();
                _sfxPlayer.PlaySfxFromHit(_launchSfx);
            }

            _rocketPool ??= new ComponentPool<FireworkRocket>(_rocketPrefab, _rocketRoot);
            FireworkRocket rocket = _rocketPool.Rent();
            _burstByRocket[rocket] = new BurstRequest(color, burstCount);
            rocket.Play(from, apex, color, BurstAtApex);
        }

        public void LaunchInTurn(Vector2 from, Vector2 apex, Color color, int burstCount)
        {
            _waitingLaunches.Enqueue(new LaunchRequest(from, apex, new BurstRequest(color, burstCount)));
        }

        public void Explode(Vector2 position, Color color, int burstCount, float maxSpeed)
        {
            _sfxPlayer.PlaySfx(_burstSfx, _syncTimings.Firework.PickBurstShape());
            _particleBurstSpawner.Burst(position, color, burstCount, maxSpeed);
        }

        private void Update()
        {
            if (_waitingLaunches.Count > 0 && CanPlayLaunchSfx)
            {
                LaunchRequest request = _waitingLaunches.Dequeue();
                Launch(request.From, request.Apex, request.Burst.Color, request.Burst.Count);
            }
        }

        private void BurstAtApex(FireworkRocket rocket, Vector2 apex)
        {
            BurstRequest request = _burstByRocket[rocket];
            _burstByRocket.Remove(rocket);
            _rocketPool.Return(rocket);
            Explode(apex, request.Color, request.Count, _burstMaxSpeed);
        }

        private readonly struct BurstRequest
        {
            public BurstRequest(Color color, int count)
            {
                Color = color;
                Count = count;
            }

            public Color Color { get; }

            public int Count { get; }
        }

        private readonly struct LaunchRequest
        {
            public LaunchRequest(Vector2 from, Vector2 apex, BurstRequest burst)
            {
                From = from;
                Apex = apex;
                Burst = burst;
            }

            public Vector2 From { get; }

            public Vector2 Apex { get; }

            public BurstRequest Burst { get; }
        }
    }
}
