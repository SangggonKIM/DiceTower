using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class RollButtonView : ViewBase
    {
        [SerializeField] private Button _rollButton;

        private RollService _rollService;

        public void Construct(RollService rollService)
        {
            _rollService = rollService;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollButton.onClick.AddListener(RollAllDice);
        }

        protected override void Unsubscribe()
        {
            _rollButton.onClick.RemoveListener(RollAllDice);
        }

        private void RollAllDice()
        {
            _rollService.RollAllDice();
        }
    }
}
