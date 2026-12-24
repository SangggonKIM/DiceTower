using System;
using UnityEngine;

namespace Game.UI
{
    [CreateAssetMenu(fileName = "dice_stand_looks", menuName = "DiceTower/Feel/Dice Stand Looks")]
    public sealed class DiceStandLookTable : ScriptableObject
    {
        [Tooltip("희귀도마다 한 줄.")]
        [SerializeField] private DiceStandLook[] _looks = Array.Empty<DiceStandLook>();

        public DiceStandLook FindLook(string rarity)
        {
            return Array.Find(_looks, look => look.Rarity == rarity) ?? _looks[0];
        }
    }
}
