using TMPro;
using UnityEngine;

namespace Game.UI
{
    public sealed class LoadingPopupView : MonoBehaviour, ILoadingPopup
    {
        [SerializeField] private TMP_Text _messageText;

        public void Show(string message)
        {
            _messageText.text = message;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
