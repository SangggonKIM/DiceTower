using System.Collections.Generic;

namespace Game.Data
{
    // Title Data 키 = Mock JSON 파일 이름(Resources/MockTables/<키>.json). 부팅 때 이 목록을 한 번에 요청한다.
    public static class TableKeys
    {
        public const string Dice = "DiceTable";
        public const string Upgrade = "UpgradeTable";
        public const string Combo = "ComboTable";
        public const string Augment = "AugmentTable";
        public const string Balance = "BalanceTable";

        public static readonly IReadOnlyList<string> All = new[] { Dice, Upgrade, Combo, Augment, Balance };
    }
}
