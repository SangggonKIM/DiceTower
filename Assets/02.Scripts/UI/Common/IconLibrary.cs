using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    // 테이블 행이 가리키는 이름으로 스프라이트를 찾는다. 어떤 값이 이름인지는 하위 클래스가 정한다.
    public abstract class IconLibrary : MonoBehaviour
    {
        [SerializeField] private Sprite[] _icons;

        private readonly Dictionary<string, Sprite> _iconByName = new Dictionary<string, Sprite>();

        protected Sprite FindIconByName(string iconName, string rowId)
        {
            if (_iconByName.Count == 0)
            {
                IndexIcons();
            }

            if (!_iconByName.TryGetValue(iconName, out Sprite icon))
            {
                throw new InvalidOperationException($"{GetType().Name}에 없는 아이콘: {iconName} ({rowId})");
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
