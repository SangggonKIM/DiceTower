using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼·단축키로 여닫는 팝업 공용 부품. 화면 View가 붙여 쓰고 열림·닫힘 이벤트만 받는다.
    // 닫힘은 누른 순간 바로 알리고, 창 그림만 퇴장 연출이 끝난 뒤 꺼진다.
    public sealed class PopupToggle : MonoBehaviour
    {
        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private PopupMotionView _motion;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Key _toggleKey = Key.None;

        public event Action OnOpened;

        public event Action OnClosed;

        public bool IsOpen { get; private set; }

        private bool IsLocked { get; set; }

        // 잠긴 동안에는 버튼과 단축키로 열리지 않는다.
        public void Lock()
        {
            IsLocked = true;
            Close();
        }

        public void Unlock()
        {
            IsLocked = false;
        }

        public void Open()
        {
            if (IsOpen || IsLocked)
            {
                return;
            }

            IsOpen = true;
            _popupRoot.SetActive(true);
            _motion.PlayEnter();
            OnOpened?.Invoke();
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            _motion.PlayExit(HidePopup);
            OnClosed?.Invoke();
        }

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
                return;
            }

            Open();
        }

        private void HidePopup()
        {
            _popupRoot.SetActive(false);
        }

        private void Awake()
        {
            HidePopup();
            _openButton.onClick.AddListener(Toggle);
            _closeButton.onClick.AddListener(Close);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_toggleKey != Key.None && keyboard != null && keyboard[_toggleKey].wasPressedThisFrame)
            {
                Toggle();
            }
        }

        private void OnDestroy()
        {
            _openButton.onClick.RemoveListener(Toggle);
            _closeButton.onClick.RemoveListener(Close);
        }
    }
}
