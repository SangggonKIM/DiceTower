namespace Game.Outgame.Shop
{
    public readonly struct DicePurchaseQuote
    {
        public DicePurchaseQuote(int quantity, double totalPrice, bool canAfford)
        {
            Quantity = quantity;
            TotalPrice = totalPrice;
            CanAfford = canAfford;
        }

        // 통이 꽉 차면 0이다.
        public int Quantity { get; }

        public double TotalPrice { get; }

        public bool CanAfford { get; }
    }
}
