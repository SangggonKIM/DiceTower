using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    // 뽑기 연출 한 번에 보여 줄 것. StopIcons와 StopPlaces는 고를 아이템 순서로 짝이 맞는다.
    public sealed class LootDraw
    {
        public LootDraw(IReadOnlyList<Sprite> stopIcons, IReadOnlyList<RectTransform> stopPlaces, IReadOnlyList<Sprite> passingIcons, bool keepsChest)
        {
            StopIcons = stopIcons;
            StopPlaces = stopPlaces;
            PassingIcons = passingIcons;
            KeepsChest = keepsChest;
        }

        public IReadOnlyList<Sprite> StopIcons { get; }

        public IReadOnlyList<RectTransform> StopPlaces { get; }

        public IReadOnlyList<Sprite> PassingIcons { get; }

        // 바꿀 칸 줄이 상자 자리에 뜨면 false.
        public bool KeepsChest { get; }
    }
}
