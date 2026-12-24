using System;

namespace Game.Outgame.Shop
{
    // 수량 선택 상태(1씩, 초기화, +10, MAX). MAX는 고른 순간이 아니라 견적을 낼 때마다 살 수 있는 최대를 따라간다(최소 1개).
    public sealed class ShopQuantitySelection
    {
        private const int MinQuantity = 1;
        // 화면이 수량을 도미노 패 두 장(자리마다 숫자 하나)으로 보여 줘서 99개가 한 번에 살 수 있는 끝이다.
        private const int MaxQuantity = 99;

        private int _selectedQuantity = MinQuantity;
        private bool _isMaxSelected;

        public void Select(int quantity)
        {
            _isMaxSelected = false;
            _selectedQuantity = Math.Clamp(quantity, MinQuantity, MaxQuantity);
        }

        public void SelectMax()
        {
            _isMaxSelected = true;
        }

        public int ResolveQuantity(int remainingRoom, Func<int> countAffordable)
        {
            return _isMaxSelected
                ? Math.Clamp(countAffordable(), MinQuantity, MaxQuantity)
                : Math.Min(_selectedQuantity, remainingRoom);
        }
    }
}
