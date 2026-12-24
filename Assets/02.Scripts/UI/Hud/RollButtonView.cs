using Game.Common;
using Game.Ingame;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 5-1: ROLL 버튼 또는 SPACE를 누르면 충전, 떼면 토스. 짧게 누르면 빠른 굴림.
    // 기획서 8절: 주사위가 들어오는 동안은 잠근다. 글자와 연출은 RollSlotPresenter가 맡는다.
    public sealed class RollButtonView : ViewBase, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Button _rollButton;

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
            _chargeRollInput.OnPhaseChanged += AllowRollOnPhaseChanged;
            _entrance.OnEntranceOpenChanged += AllowRollOnEntranceChanged;
            AllowRollByState();
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnPhaseChanged -= AllowRollOnPhaseChanged;
            _entrance.OnEntranceOpenChanged -= AllowRollOnEntranceChanged;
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

        private void AllowRollOnPhaseChanged(RollPhase phase)
        {
            AllowRollByState();
        }

        private void AllowRollOnEntranceChanged(bool isEntranceOpen)
        {
            AllowRollByState();
        }

        private void AllowRollByState()
        {
            RollPhase phase = _chargeRollInput.Phase;
            bool isLoading = phase == RollPhase.Idle && _entrance.IsEntranceOpen;
            _rollButton.interactable = (phase == RollPhase.Idle && !isLoading) || phase == RollPhase.Charging;
        }
    }
}
