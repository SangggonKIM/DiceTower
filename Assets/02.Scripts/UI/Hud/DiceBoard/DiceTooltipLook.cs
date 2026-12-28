using System;
using UnityEngine;

namespace Game.UI
{
    // 희귀도 하나의 말풍선 연출. 희귀할수록 값을 크게 잡는다.
    [Serializable]
    public sealed class DiceTooltipLook : TooltipLook
    {
        [Tooltip("DiceTable의 Rarity.")]
        [SerializeField] private string _rarity;

        public string Rarity
        {
            get { return _rarity; }
        }
    }
}
