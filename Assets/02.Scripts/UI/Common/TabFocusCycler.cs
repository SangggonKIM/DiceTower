using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // Tab은 다음 칸, Shift+Tab은 이전 칸. 지금 쓸 수 없는 칸은 건너뛴다.
    public sealed class TabFocusCycler : MonoBehaviour
    {
        [SerializeField] private Selectable[] _focusOrder = Array.Empty<Selectable>();

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            {
                MoveFocus(keyboard.shiftKey.isPressed ? -1 : 1);
            }
        }

        private void MoveFocus(int direction)
        {
            GameObject focusedObject = EventSystem.current.currentSelectedGameObject;
            int focusedIndex = Array.FindIndex(_focusOrder, selectable => selectable.gameObject == focusedObject);
            if (focusedIndex < 0)
            {
                focusedIndex = direction > 0 ? _focusOrder.Length - 1 : 0;
            }

            for (int step = 1; step < _focusOrder.Length; step++)
            {
                int nextIndex = (focusedIndex + direction * step + _focusOrder.Length * step) % _focusOrder.Length;
                if (_focusOrder[nextIndex].IsInteractable())
                {
                    _focusOrder[nextIndex].Select();
                    return;
                }
            }
        }
    }
}
