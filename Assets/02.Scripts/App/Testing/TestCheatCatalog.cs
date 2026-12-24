using System.Collections.Generic;

namespace Game.App
{
    // 테스트 패널의 버튼 목록. 버튼을 늘리려면 여기에 한 줄을 더한다.
    public static class TestCheatCatalog
    {
        private const double SmallGold = 1000;
        private const int FewDice = 10;
        private const int ManyDice = 100;

        public static IReadOnlyList<TestCheatGroup> CreateGroups()
        {
            return new[]
            {
                new TestCheatGroup(
                    "골드",
                    new LiveStateCheat("+1K", (state, tables) => state.GrantGold(SmallGold)),
                    new LiveStateCheat("x10", (state, tables) => TestStateGrants.MultiplyGold(state, 10)),
                    new LiveStateCheat("x1000", (state, tables) => TestStateGrants.MultiplyGold(state, 1000)),
                    new SaveEditCheat("0으로", TestSaveEdits.EmptyGold)),
                new TestCheatGroup(
                    "주사위",
                    new LiveStateCheat("+10", (state, tables) => TestStateGrants.AddStartDice(state, tables.Balance, FewDice)),
                    new LiveStateCheat("+100", (state, tables) => TestStateGrants.AddStartDice(state, tables.Balance, ManyDice)),
                    new LiveStateCheat("통 가득", (state, tables) => TestStateGrants.AddStartDice(state, tables.Balance, tables.Balance.MaxDiceCount)),
                    new SaveEditCheat("전부 GOLDEN", TestSaveEdits.ReplaceAllDiceWithTopRank)),
                new TestCheatGroup(
                    "도감 / 아이템",
                    new SaveEditCheat("도감 전부", TestSaveEdits.DiscoverAllItems),
                    new SaveEditCheat("도감 1개 남김", TestSaveEdits.LeaveOneItemUndiscovered),
                    new SaveEditCheat("칸 채우기", TestSaveEdits.FillInventory),
                    new SaveEditCheat("칸 비우기", TestSaveEdits.EmptyInventory)),
                new TestCheatGroup(
                    "강화",
                    new SaveEditCheat("전부 최대", TestSaveEdits.MaxOutUpgrades),
                    new SaveEditCheat("초기화", TestSaveEdits.ResetUpgrades)),
                new TestCheatGroup(
                    "증강",
                    new SaveEditCheat("선택창 열기", TestSaveEdits.ReachNextAugmentThreshold),
                    new SaveEditCheat("하나씩 전부", TestSaveEdits.OwnEveryAugmentOnce),
                    new SaveEditCheat("초기화", TestSaveEdits.ResetAugments)),
                new TestCheatGroup(
                    "진행",
                    new SaveEditCheat("클리어 직전", TestSaveEdits.PrepareClearOnNextRoll),
                    new SaveEditCheat("무한 모드", TestSaveEdits.EnterEndlessMode),
                    new NewGameCheat("처음부터")),
            };
        }
    }
}
