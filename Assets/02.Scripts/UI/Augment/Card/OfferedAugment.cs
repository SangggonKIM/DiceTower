using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 선택지 한 자리에 보일 증강과, 지금까지 가진 개수.
    public readonly struct OfferedAugment
    {
        public OfferedAugment(AugmentRow augment, Sprite icon, int stackCount)
        {
            Augment = augment;
            Icon = icon;
            StackCount = stackCount;
        }

        public AugmentRow Augment { get; }

        public Sprite Icon { get; }

        public int StackCount { get; }

        public bool IsNew
        {
            get { return StackCount == 0; }
        }
    }
}
