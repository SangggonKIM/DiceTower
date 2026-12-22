using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    public sealed class GoldView : ViewBase
    {
        [SerializeField] private TMP_Text _goldText;
        [SerializeField] private TMP_Text _diceCountText;

        private GameState _state;

        public void Construct(GameState state)
        {
            _state = state;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnGoldChanged += RenderGold;
            RenderGold(_state.Gold);
            _diceCountText.text = NumberFormatter.Format(_state.TotalDiceCount);
        }

        protected override void Unsubscribe()
        {
            _state.OnGoldChanged -= RenderGold;
        }

        private void RenderGold(double gold)
        {
            _goldText.text = NumberFormatter.Format(gold);
        }
    }
}
