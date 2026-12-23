namespace Game.Outgame.Shop
{
    public readonly struct ShopQuote
    {
        public ShopQuote(int quantity, double totalPrice, bool canAfford)
        {
            Quantity = quantity;
            TotalPrice = totalPrice;
            CanAfford = canAfford;
        }

        // 더 살 수 없으면(통이 꽉 참, 모두 승급함) 0이다.
        public int Quantity { get; }

        public double TotalPrice { get; }

        public bool CanAfford { get; }
    }
}
