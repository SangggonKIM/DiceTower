using System;
using UnityEngine;

namespace Game.UI
{
    [CreateAssetMenu(fileName = "dice_arrival_tiers", menuName = "DiceTower/Feel/Dice Arrival Tiers")]
    public sealed class DiceArrivalTierTable : ScriptableObject
    {
        [Tooltip("한꺼번에 들어온 개수가 적은 단계부터 차례로.")]
        [SerializeField] private DiceArrivalTier[] _tiers = Array.Empty<DiceArrivalTier>();

        public DiceArrivalTier FindTier(int addedCount)
        {
            DiceArrivalTier reachedTier = _tiers[0];
            foreach (DiceArrivalTier tier in _tiers)
            {
                if (addedCount >= tier.MinAddedCount)
                {
                    reachedTier = tier;
                }
            }

            return reachedTier;
        }
    }
}
