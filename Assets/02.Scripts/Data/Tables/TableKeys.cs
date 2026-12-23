using System.Collections.Generic;

namespace Game.Data
{
    // Title Data 키와 Mock JSON 파일 이름(Resources/MockTables/<키>.json)이 같아야 Mock 전환이 동작한다.
    public static class TableKeys
    {
        public const string Dice = "DiceTable";
        public const string Upgrade = "UpgradeTable";
        public const string Combo = "ComboTable";
        public const string Augment = "AugmentTable";
        public const string Balance = "BalanceTable";
        public const string Item = "ItemTable";

        public static readonly IReadOnlyList<string> All = new[] { Dice, Upgrade, Combo, Augment, Balance, Item };
    }
}
