using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.UI
{
    // 골드는 무언가를 살 때만 줄어든다. 구매 화면마다 소리를 붙이지 않고 골드가 줄어든 순간을 구매 확정으로 본다.
    public sealed class PurchaseSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _buySfx;

        private ISfxPlayer _sfxPlayer;
        private GameState _state;
        private double _previousGold;

        public void Construct(ISfxPlayer sfxPlayer, GameState state)
        {
            _sfxPlayer = sfxPlayer;
            _state = state;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _previousGold = _state.Gold;
            _state.OnGoldChanged += PlayWhenGoldSpent;
        }

        protected override void Unsubscribe()
        {
            _state.OnGoldChanged -= PlayWhenGoldSpent;
        }

        private void PlayWhenGoldSpent(double gold)
        {
            if (gold < _previousGold)
            {
                _sfxPlayer.PlaySfx(_buySfx);
            }

            _previousGold = gold;
        }
    }
}
