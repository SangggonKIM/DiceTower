using Game.Common;
using Game.Ingame;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 5-1: ROLL 버튼 또는 SPACE를 누르면 충전, 떼면 토스. 짧게 누르면 빠른 굴림.
    // 기획서 8절: 주사위가 들어오는 동안은 LOAD로 잠근다.
    public sealed class RollButtonView : ViewBase, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private const string RollLabel = "ROLL";
        private const string ChargingLabel = "SHAKE";
        private const string BusyLabel = "....";
        private const string LoadingLabel = "LOAD";

        [SerializeField] private Button _rollButton;
        [SerializeField] private TMP_Text _labelText;

        private IChargeRollInput _chargeRollInput;
        private IDiceTubEntrance _entrance;
        private IGameCursor _gameCursor;

        public void Construct(IChargeRollInput chargeRollInput, IDiceTubEntrance entrance, IGameCursor gameCursor)
        {
            _chargeRollInput = chargeRollInput;
            _entrance = entrance;
            _gameCursor = gameCursor;
            CompleteBinding();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _gameCursor?.ShowRoulette();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _gameCursor?.ShowPointer();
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
            _chargeRollInput.OnPhaseChanged += RenderOnPhaseChanged;
            _entrance.OnEntranceOpenChanged += RenderOnEntranceChanged;
            RenderRollButton();
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnPhaseChanged -= RenderOnPhaseChanged;
            _entrance.OnEntranceOpenChanged -= RenderOnEntranceChanged;
            _gameCursor.ShowPointer();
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

        private void RenderOnPhaseChanged(RollPhase phase)
        {
            RenderRollButton();
        }

        private void RenderOnEntranceChanged(bool isEntranceOpen)
        {
            RenderRollButton();
        }

        private void RenderRollButton()
        {
            RollPhase phase = _chargeRollInput.Phase;
            bool isLoading = phase == RollPhase.Idle && _entrance.IsEntranceOpen;
            _rollButton.interactable = (phase == RollPhase.Idle && !isLoading) || phase == RollPhase.Charging;
            _labelText.text = phase == RollPhase.Charging ? ChargingLabel
                : phase != RollPhase.Idle ? BusyLabel
                : isLoading ? LoadingLabel
                : RollLabel;
        }
    }
}
