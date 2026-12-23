namespace Game.Outgame.Item
{
    public enum ItemClaimStatus
    {
        Claimed,

        // 아이템은 반영됐고 dirty로 남아 다음 저장 주기에 다시 저장된다.
        ClaimedButSaveFailed,
        NoReward,
        InvalidChoice,
        AlreadySaving,
    }
}
