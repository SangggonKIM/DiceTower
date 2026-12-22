namespace Game.Outgame.Shop
{
    public enum DicePurchaseStatus
    {
        Purchased,

        // 구매는 반영됐고 dirty로 남아 다음 저장 주기에 다시 저장된다.
        PurchasedButSaveFailed,
        NotAffordable,
        AlreadyPurchasing,
    }
}
