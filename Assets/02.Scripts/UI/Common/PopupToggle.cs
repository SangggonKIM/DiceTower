using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼·단축키로 여닫는 팝업 공용 부품. 화면 View가 붙여 쓰고 열림·닫힘 이벤트만 받는다.
    public sealed class PopupToggle : MonoBehaviour
    {
        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Key _toggleKey = Key.None;

        public event Action OnOpened;

        public event Action OnClosed;

        public bool IsOpen
        {
            get { return _popupRoot.activeSelf; }
        }

        public void Open()
        {
            if (IsOpen)
            {
                return;
            }

            _popupRoot.SetActive(true);
            OnOpened?.Invoke();
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            _popupRoot.SetActive(false);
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

        private void Awake()
        {
            _popupRoot.SetActive(false);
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
