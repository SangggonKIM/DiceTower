using System;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    public sealed class FlyingIconSpawner : MonoBehaviour, IFlyingIconSpawner
    {
        [SerializeField] private FlyingIcon _pipPrefab;
        [SerializeField] private FlyingIcon _coinPrefab;
        [SerializeField] private Transform _iconRoot;

        private ComponentPool<FlyingIcon> _pipPool;
        private ComponentPool<FlyingIcon> _coinPool;

        public void FlyIcon(FlyingIconKind kind, Vector3 from, Vector3 to, float delaySeconds, float flightSeconds, Action onArrived)
        {
            ComponentPool<FlyingIcon> pool = FindPool(kind);
            pool.Rent().Fly(from, to, delaySeconds, flightSeconds, onArrived, pool.Return);
        }

        private ComponentPool<FlyingIcon> FindPool(FlyingIconKind kind)
        {
            if (kind == FlyingIconKind.Coin)
            {
                return _coinPool ??= new ComponentPool<FlyingIcon>(_coinPrefab, _iconRoot);
            }

            return _pipPool ??= new ComponentPool<FlyingIcon>(_pipPrefab, _iconRoot);
        }
    }
}
