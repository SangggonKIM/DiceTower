using System;
using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // ItemTable의 Icon 값(스프라이트 이름)으로 04.Sprites/Items의 아이콘을 찾는다.
    public sealed class ItemIconLibrary : MonoBehaviour, IItemIconLookup
    {
        [SerializeField] private Sprite[] _icons;

        private readonly Dictionary<string, Sprite> _iconByName = new Dictionary<string, Sprite>();

        public Sprite FindIcon(ItemRow item)
        {
            if (_iconByName.Count == 0)
            {
                IndexIcons();
            }

            if (!_iconByName.TryGetValue(item.Icon, out Sprite icon))
            {
                throw new InvalidOperationException($"ItemIconLibrary에 없는 아이콘: {item.Icon} ({item.Id})");
            }

            return icon;
        }

        private void IndexIcons()
        {
            foreach (Sprite icon in _icons)
            {
                _iconByName[icon.name] = icon;
            }
        }
    }
}
