using System;

namespace Game.Outgame.Shop
{
    // 수량 선택 상태(1씩, x1, x10, MAX). MAX는 고른 순간이 아니라 견적을 낼 때마다 살 수 있는 최대를 따라간다(최소 1개).
    public sealed class ShopQuantitySelection
    {
        private const int MinQuantity = 1;

        private int _selectedQuantity = MinQuantity;
        private bool _isMaxSelected;

        public void Select(int quantity)
        {
            _isMaxSelected = false;
            _selectedQuantity = Math.Max(MinQuantity, quantity);
        }

        public void SelectMax()
        {
            _isMaxSelected = true;
        }

        public int ResolveQuantity(int remainingRoom, Func<int> countAffordable)
        {
            return _isMaxSelected
                ? Math.Max(MinQuantity, countAffordable())
                : Math.Min(_selectedQuantity, remainingRoom);
        }
    }
}
