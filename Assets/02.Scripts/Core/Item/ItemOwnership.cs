using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // GameState가 들고 있는 아이템 관련 저장 값 묶음(기획서 19절).
    public sealed class ItemOwnership
    {
        private ItemOwnership(List<string> itemIds, List<string> discoveredItemIds, int claimedGiftCount)
        {
            ItemIds = itemIds;
            DiscoveredItemIds = discoveredItemIds;
            ClaimedGiftCount = claimedGiftCount;
        }

        public List<string> ItemIds { get; }

        public List<string> DiscoveredItemIds { get; }

        public int ClaimedGiftCount { get; }

        public static ItemOwnership Empty()
        {
            return new ItemOwnership(new List<string>(), new List<string>(), 0);
        }

        public static ItemOwnership FromSaveData(SaveData saveData)
        {
            return new ItemOwnership(
                new List<string>(saveData.ItemIds ?? new string[0]),
                new List<string>(saveData.DiscoveredItemIds ?? new string[0]),
                saveData.ClaimedGiftCount);
        }
    }
}
