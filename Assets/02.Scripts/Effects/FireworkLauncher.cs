using System.Collections.Generic;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    public sealed class FireworkLauncher : MonoBehaviour, IFireworkLauncher
    {
        [SerializeField] private FireworkRocket _rocketPrefab;
        [SerializeField] private Transform _rocketRoot;
        [SerializeField] private float _burstMaxSpeed = 2.76f;

        private readonly Dictionary<FireworkRocket, BurstRequest> _burstByRocket = new Dictionary<FireworkRocket, BurstRequest>();
        private ComponentPool<FireworkRocket> _rocketPool;
        private IParticleBurstSpawner _particleBurstSpawner;

        public void Construct(IParticleBurstSpawner particleBurstSpawner)
        {
            _particleBurstSpawner = particleBurstSpawner;
        }

        public void Launch(Vector2 from, Vector2 apex, Color color, int burstCount)
        {
            _rocketPool ??= new ComponentPool<FireworkRocket>(_rocketPrefab, _rocketRoot);
            FireworkRocket rocket = _rocketPool.Rent();
            _burstByRocket[rocket] = new BurstRequest(color, burstCount);
            rocket.Play(from, apex, color, BurstAtApex);
        }

        private void BurstAtApex(FireworkRocket rocket, Vector2 apex)
        {
            BurstRequest request = _burstByRocket[rocket];
            _burstByRocket.Remove(rocket);
            _rocketPool.Return(rocket);
            _particleBurstSpawner.Burst(apex, request.Color, request.Count, _burstMaxSpeed);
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
    }
}
