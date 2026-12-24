using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // ItemTable의 Icon 값(스프라이트 이름)으로 04.Sprites/Items의 아이콘을 찾는다.
    public sealed class ItemIconLibrary : IconLibrary, IItemIconLookup
    {
        public Sprite FindIcon(ItemRow item)
        {
            return FindIconByName(item.Icon, item.Id);
        }
    }
}
