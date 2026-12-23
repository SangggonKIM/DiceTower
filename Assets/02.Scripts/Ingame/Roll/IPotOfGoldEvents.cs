using System;
using Game.Data;

namespace Game.Ingame
{
    public interface IPotOfGoldEvents
    {
        // 받은 골드. 인벤토리 슬롯에서 동전이 날아가는 연출을 붙인다.
        event Action<ItemRow, double> OnInterestPaid;

        // 0~1. 슬롯 아래 진행 바.
        float Progress { get; }

        ItemRow InterestItem { get; }
    }
}
