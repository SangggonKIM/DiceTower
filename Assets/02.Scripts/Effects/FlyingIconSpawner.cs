using System;
using Game.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Effects
{
    public sealed class FlyingIconSpawner : MonoBehaviour, IFlyingIconSpawner
    {
        [FormerlySerializedAs("_pipPrefab")]
        [SerializeField] private FlyingIcon _gemPrefab;
        [SerializeField] private FlyingIcon _coinPrefab;
        [SerializeField] private Transform _iconRoot;

        private ComponentPool<FlyingIcon> _gemPool;
        private ComponentPool<FlyingIcon> _coinPool;

        public void FlyIcon(FlyingIconKind kind, Color color, Vector3 from, Vector3 to, float delaySeconds, float flightSeconds, Action onArrived)
        {
            ComponentPool<FlyingIcon> pool = FindPool(kind);
            pool.Rent().Fly(color, from, to, delaySeconds, flightSeconds, onArrived, pool.Return);
        }

        private ComponentPool<FlyingIcon> FindPool(FlyingIconKind kind)
        {
            if (kind == FlyingIconKind.Coin)
            {
                return _coinPool ??= new ComponentPool<FlyingIcon>(_coinPrefab, _iconRoot);
            }

            return _gemPool ??= new ComponentPool<FlyingIcon>(_gemPrefab, _iconRoot);
        }
    }
}
