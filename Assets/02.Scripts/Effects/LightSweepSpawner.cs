using System;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    public sealed class LightSweepSpawner : MonoBehaviour, ILightSweepSpawner
    {
        [SerializeField] private LightSweep _sweepPrefab;
        [SerializeField] private Transform _sweepRoot;

        private ComponentPool<LightSweep> _sweepPool;

        public void ShowSweep(Func<Vector2> findCenter, float size)
        {
            _sweepPool ??= new ComponentPool<LightSweep>(_sweepPrefab, _sweepRoot);
            _sweepPool.Rent().Play(findCenter, size, _sweepPool.Return);
        }
    }
}
