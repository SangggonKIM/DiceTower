using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 주사위 하나의 겉모습: 테이블의 색과 희귀도.
    public readonly struct DieLook
    {
        // 선물 상자로 포장된 동안에는 희귀도가 드러나지 않게 한다.
        public static readonly DieLook Wrapped = new DieLook(Color.white, Rarities.Common);

        public DieLook(Color tint, string rarity)
        {
            Tint = tint;
            Rarity = rarity;
        }

        public Color Tint { get; }

        public string Rarity { get; }
    }
}
