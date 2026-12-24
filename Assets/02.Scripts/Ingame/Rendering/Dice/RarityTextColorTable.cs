using System;
using UnityEngine;

namespace Game.Ingame
{
    // 희귀도별 연출 글자의 빛 색. 주사위 몸통 색(DiceTable)은 형광이라 글자에는 카지노 팔레트에서 고른 색을 쓴다.
    [CreateAssetMenu(fileName = "rarity_text_colors", menuName = "DiceTower/Dice/Rarity Text Color Table")]
    public sealed class RarityTextColorTable : ScriptableObject
    {
        [Tooltip("첫 줄은 목록에 없는 희귀도에도 쓴다.")]
        [SerializeField] private RarityTextColor[] _colors;

        public Color FindColor(string rarity)
        {
            foreach (RarityTextColor entry in _colors)
            {
                if (entry.Rarity == rarity)
                {
                    return entry.Color;
                }
            }

            return _colors[0].Color;
        }

        [Serializable]
        private struct RarityTextColor
        {
            public string Rarity;
            public Color Color;
        }
    }
}
