namespace Game.Outgame.Augment
{
    public enum AugmentPickStatus
    {
        Picked,

        // 증강은 반영됐고 dirty로 남아 다음 저장 주기에 다시 저장된다.
        PickedButSaveFailed,
        NoOffer,
        AlreadySaving,
    }
}
