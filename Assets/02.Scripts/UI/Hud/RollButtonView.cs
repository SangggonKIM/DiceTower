using Game.Common;
using Game.Ingame;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class RollButtonView : ViewBase
    {
        [SerializeField] private Button _rollButton;

        private IQuickRollInput _quickRollInput;

        public void Construct(IQuickRollInput quickRollInput)
        {
            _quickRollInput = quickRollInput;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollButton.onClick.AddListener(StartQuickRoll);
            _quickRollInput.OnPhaseChanged += RenderInteractable;
            RenderInteractable(_quickRollInput.Phase);
        }

        protected override void Unsubscribe()
        {
            _rollButton.onClick.RemoveListener(StartQuickRoll);
            _quickRollInput.OnPhaseChanged -= RenderInteractable;
        }

        private void StartQuickRoll()
        {
            _quickRollInput.TryStartQuickRoll();
        }

        private void RenderInteractable(RollPhase phase)
        {
            _rollButton.interactable = phase == RollPhase.Idle;
        }
    }
}
