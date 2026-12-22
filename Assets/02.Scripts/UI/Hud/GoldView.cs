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
            RenderState();
        }

        protected override void Unsubscribe()
        {
        }

        private void RenderState()
        {
            _goldText.text = NumberFormatter.Format(_state.Gold);
            _diceCountText.text = NumberFormatter.Format(_state.TotalDiceCount);
        }
    }
}
