using Game.Common;
using Game.Ingame;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 5-1: ROLL 버튼 또는 SPACE를 누르면 충전, 떼면 토스. 짧게 누르면 빠른 굴림.
    public sealed class RollButtonView : ViewBase, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Button _rollButton;

        private IChargeRollInput _chargeRollInput;

        public void Construct(IChargeRollInput chargeRollInput)
        {
            _chargeRollInput = chargeRollInput;
            CompleteBinding();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                _chargeRollInput?.TryBeginCharge();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                _chargeRollInput?.ReleaseCharge();
            }
        }

        protected override void Subscribe()
        {
            _chargeRollInput.OnPhaseChanged += RenderInteractable;
            RenderInteractable(_chargeRollInput.Phase);
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnPhaseChanged -= RenderInteractable;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_chargeRollInput == null || keyboard == null)
            {
                return;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                _chargeRollInput.TryBeginCharge();
            }
            else if (keyboard.spaceKey.wasReleasedThisFrame)
            {
                _chargeRollInput.ReleaseCharge();
            }
        }

        private void RenderInteractable(RollPhase phase)
        {
            _rollButton.interactable = phase == RollPhase.Idle || phase == RollPhase.Charging;
        }
    }
}
