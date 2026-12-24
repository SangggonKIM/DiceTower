using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.App
{
    public static class TestSaveEdits
    {
        public static void EmptyGold(SaveData saveData, GameTables tables)
        {
            saveData.Gold = 0;
        }

        public static void ReplaceAllDiceWithTopRank(SaveData saveData, GameTables tables)
        {
            saveData.DiceCounts = new[]
            {
                new DiceCountEntry { DiceId = tables.Balance.RankUp.TopDiceId, Count = CountDice(saveData) },
            };
        }

        public static void DiscoverAllItems(SaveData saveData, GameTables tables)
        {
            saveData.DiscoveredItemIds = ListItemIds(tables).ToArray();
        }

        // 남은 하나는 첫 선물 상자에서 반드시 나온다(도감에 없는 것 우선). 상자가 있도록 받은 수를 0으로 되돌리고 주사위를 채운다.
        public static void LeaveOneItemUndiscovered(SaveData saveData, GameTables tables)
        {
            string leftItemId = ListItemIds(tables).Last(itemId => !saveData.ItemIds.Contains(itemId));
            saveData.DiscoveredItemIds = ListItemIds(tables).Where(itemId => itemId != leftItemId).ToArray();
            saveData.ClaimedGiftCount = 0;
            FillDiceUpTo(saveData, tables, (int)Math.Ceiling(tables.Item.GiftBaseDice));
        }

        public static void FillInventory(SaveData saveData, GameTables tables)
        {
            saveData.ItemIds = saveData.ItemIds.Union(ListItemIds(tables)).Take(tables.Item.InventorySize).ToArray();
            saveData.DiscoveredItemIds = saveData.DiscoveredItemIds.Union(saveData.ItemIds).ToArray();
        }

        public static void EmptyInventory(SaveData saveData, GameTables tables)
        {
            saveData.ItemIds = Array.Empty<string>();
        }

        public static void MaxOutUpgrades(SaveData saveData, GameTables tables)
        {
            saveData.UpgradeLevels = tables.Upgrade.Upgrades
                .Select(upgrade => new UpgradeLevelEntry { UpgradeId = upgrade.Id, Level = upgrade.MaxLevel })
                .ToArray();
        }

        public static void ResetUpgrades(SaveData saveData, GameTables tables)
        {
            saveData.UpgradeLevels = Array.Empty<UpgradeLevelEntry>();
        }

        public static void OwnEveryAugmentOnce(SaveData saveData, GameTables tables)
        {
            saveData.AugmentIds = tables.Augment.Augments.Select(augment => augment.Id).ToArray();
        }

        // 누적 획득 골드가 남아 있으면 넘긴 기준 수만큼 선택창이 연달아 열린다.
        public static void ResetAugments(SaveData saveData, GameTables tables)
        {
            saveData.AugmentIds = Array.Empty<string>();
            saveData.TotalEarnedGold = 0;
        }

        public static void ReachNextAugmentThreshold(SaveData saveData, GameTables tables)
        {
            double nextThreshold = tables.Augment.FirstThreshold * Math.Pow(tables.Augment.ThresholdGrowth, saveData.AugmentIds.Length);
            saveData.TotalEarnedGold = Math.Max(saveData.TotalEarnedGold, nextThreshold);
        }

        // 통을 다 채우면 강화가 없어도 한 번 굴림이 클리어 목표를 넘는다.
        public static void PrepareClearOnNextRoll(SaveData saveData, GameTables tables)
        {
            saveData.IsCleared = false;
            saveData.BestRollGold = 0;
            FillDiceUpTo(saveData, tables, tables.Balance.MaxDiceCount);
        }

        public static void EnterEndlessMode(SaveData saveData, GameTables tables)
        {
            saveData.IsCleared = true;
            saveData.BestRollGold = Math.Max(saveData.BestRollGold, tables.Balance.ClearGold);
            FillDiceUpTo(saveData, tables, tables.Balance.MaxDiceCount);
        }

        private static List<string> ListItemIds(GameTables tables)
        {
            return tables.Item.Items.Select(item => item.Id).ToList();
        }

        private static int CountDice(SaveData saveData)
        {
            return saveData.DiceCounts.Sum(entry => entry.Count);
        }

        private static void FillDiceUpTo(SaveData saveData, GameTables tables, int targetCount)
        {
            int missingCount = targetCount - CountDice(saveData);
            if (missingCount <= 0)
            {
                return;
            }

            DiceCountEntry startDice = saveData.DiceCounts.FirstOrDefault(entry => entry.DiceId == tables.Balance.StartDiceId);
            if (startDice == null)
            {
                startDice = new DiceCountEntry { DiceId = tables.Balance.StartDiceId };
                saveData.DiceCounts = saveData.DiceCounts.Append(startDice).ToArray();
            }

            startDice.Count += missingCount;
        }
    }
}
