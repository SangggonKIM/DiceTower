using System;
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
        [SerializeField] private FireworkBurstSpawner _burstSpawner;
        [SerializeField] private SfxData _launchSfx;
        [SerializeField] private SfxData _burstSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private readonly Queue<LaunchRequest> _waitingLaunches = new Queue<LaunchRequest>();
        private ComponentPool<FireworkRocket> _rocketPool;
        private ISfxPlayer _sfxPlayer;
        private float _nextLaunchSfxTime;

        public event Action<FireworkSize> OnBurst;

        private bool CanPlayLaunchSfx
        {
            get { return Time.unscaledTime >= _nextLaunchSfxTime; }
        }

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void Launch(Vector2 from, Vector2 apex, Color color, FireworkSize size)
        {
            FireworkTier tier = _burstSpawner.GetTier(size);
            if (CanPlayLaunchSfx)
            {
                _nextLaunchSfxTime = Time.unscaledTime + _syncTimings.Firework.PickLaunchGapSeconds();
                _sfxPlayer.PlaySfxFromHit(_launchSfx, tier.ShapeSfx(SfxShape.Original));
            }

            _rocketPool ??= new ComponentPool<FireworkRocket>(_rocketPrefab, _rocketRoot);
            _rocketPool.Rent().Play(from, apex, color, tier.PickRiseSeconds(), tier.RocketScale, (rocket, position) =>
            {
                _rocketPool.Return(rocket);
                Explode(position, color, size);
            });
        }

        public void LaunchInTurn(Vector2 from, Vector2 apex, Color color, FireworkSize size)
        {
            _waitingLaunches.Enqueue(new LaunchRequest(from, apex, color, size));
        }

        public void Explode(Vector2 position, Color color, FireworkSize size)
        {
            FireworkTier tier = _burstSpawner.GetTier(size);
            PlayBurstSfx(tier);
            _burstSpawner.ShowBurst(position, color, tier);
            OnBurst?.Invoke(size);
        }

        private void PlayBurstSfx(FireworkTier tier)
        {
            if (tier.OwnBurstSfx != null)
            {
                _sfxPlayer.PlaySfxFromHit(tier.OwnBurstSfx);
                return;
            }

            _sfxPlayer.PlaySfx(_burstSfx, tier.ShapeSfx(_syncTimings.Firework.PickBurstShape()));
        }

        private void Update()
        {
            if (_waitingLaunches.Count > 0 && CanPlayLaunchSfx)
            {
                LaunchRequest request = _waitingLaunches.Dequeue();
                Launch(request.From, request.Apex, request.Color, request.Size);
            }
        }

        private readonly struct LaunchRequest
        {
            public LaunchRequest(Vector2 from, Vector2 apex, Color color, FireworkSize size)
            {
                From = from;
                Apex = apex;
                Color = color;
                Size = size;
            }

            public Vector2 From { get; }

            public Vector2 Apex { get; }

            public Color Color { get; }

            public FireworkSize Size { get; }
        }
    }
}
