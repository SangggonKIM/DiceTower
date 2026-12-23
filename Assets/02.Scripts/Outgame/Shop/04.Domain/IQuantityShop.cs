using System;

namespace Game.Outgame.Shop
{
    // 수량을 골라 한 번에 사는 상점(주사위 구매, 주사위 승급). 화면과 구매 흐름은 이 약속만 본다.
    public interface IQuantityShop
    {
        event Action<ShopQuote> OnQuoteChanged;

        ShopQuote CreateQuote();

        void SelectQuantity(int quantity);

        void StepQuantity(int quantityDelta);

        void SelectMax();

        void Purchase(ShopQuote quote);
    }
}
