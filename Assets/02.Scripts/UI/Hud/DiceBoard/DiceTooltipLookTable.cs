using System;
using UnityEngine;

namespace Game.UI
{
    [CreateAssetMenu(fileName = "dice_tooltip_looks", menuName = "DiceTower/Feel/Dice Tooltip Looks")]
    public sealed class DiceTooltipLookTable : ScriptableObject
    {
        [Tooltip("희귀도마다 한 줄. 첫 줄은 목록에 없는 희귀도에도 쓴다.")]
        [SerializeField] private DiceTooltipLook[] _looks = Array.Empty<DiceTooltipLook>();

        public DiceTooltipLook FindLook(string rarity)
        {
            return Array.Find(_looks, look => look.Rarity == rarity) ?? _looks[0];
        }
    }
}
