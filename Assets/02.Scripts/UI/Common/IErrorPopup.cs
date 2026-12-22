using System;

namespace Game.UI
{
    public interface IErrorPopup
    {
        void Show(string message, Action onRetry, Action onQuit);

        void Hide();
    }
}
