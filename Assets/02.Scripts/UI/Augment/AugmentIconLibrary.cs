using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 증강 Id와 이름이 같은 04.Sprites/Augments의 아이콘을 찾는다. 테이블에 열을 더하지 않아서 배포된 Title Data를 그대로 쓴다.
    public sealed class AugmentIconLibrary : IconLibrary, IAugmentIconLookup
    {
        public Sprite FindIcon(AugmentRow augment)
        {
            return FindIconByName(augment.Id, augment.Id);
        }
    }
}
