using Game.Common;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class ErrorPopupView : ViewBase, IErrorPopup
    {
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _quitButton;

        private Action _onRetry;
        private Action _onQuit;

        public void Show(string message, Action onRetry, Action onQuit)
        {
            _messageText.text = message;
            _onRetry = onRetry;
            _onQuit = onQuit;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        protected override void Subscribe()
        {
            _retryButton.onClick.AddListener(SelectRetry);
            _quitButton.onClick.AddListener(SelectQuit);
        }

        protected override void Unsubscribe()
        {
            _retryButton.onClick.RemoveListener(SelectRetry);
            _quitButton.onClick.RemoveListener(SelectQuit);
        }

        private void Awake()
        {
            CompleteBinding();
        }

        private void SelectRetry()
        {
            Hide();
            _onRetry?.Invoke();
        }

        private void SelectQuit()
        {
            Hide();
            _onQuit?.Invoke();
        }
    }
}
