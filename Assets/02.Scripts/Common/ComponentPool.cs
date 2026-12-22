using System.Collections.Generic;
using UnityEngine;

namespace Game.Common
{
    public sealed class ComponentPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Stack<T> _idleItems = new Stack<T>();

        public ComponentPool(T prefab, Transform parent)
        {
            _prefab = prefab;
            _parent = parent;
        }

        public T Rent()
        {
            T item = _idleItems.Count > 0 ? _idleItems.Pop() : CreateItem();
            item.gameObject.SetActive(true);
            (item as IPoolable)?.OnRentFromPool();
            return item;
        }

        public void Return(T item)
        {
            (item as IPoolable)?.OnReturnToPool();
            item.gameObject.SetActive(false);
            _idleItems.Push(item);
        }

        private T CreateItem()
        {
            return Object.Instantiate(_prefab, _parent); // allow-instantiate
        }
    }
}
