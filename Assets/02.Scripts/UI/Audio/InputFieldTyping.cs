using System;
using TMPro;

namespace Game.UI
{
    // 입력칸의 글자가 바뀔 때마다 쳤는지 지웠는지 알려 준다.
    public sealed class InputFieldTyping
    {
        private readonly TMP_InputField _inputField;
        private string _previousText = string.Empty;

        public InputFieldTyping(TMP_InputField inputField)
        {
            _inputField = inputField;
        }

        public event Action OnTyped;

        public event Action OnDeleted;

        public void StartListening()
        {
            _previousText = _inputField.text;
            _inputField.onValueChanged.AddListener(CompareText);
        }

        public void StopListening()
        {
            _inputField.onValueChanged.RemoveListener(CompareText);
        }

        private static bool IsOnlyDeleted(string previousText, string changedText)
        {
            if (changedText.Length >= previousText.Length)
            {
                return false;
            }

            int sameHeadLength = 0;
            while (sameHeadLength < changedText.Length && previousText[sameHeadLength] == changedText[sameHeadLength])
            {
                sameHeadLength++;
            }

            // 여러 글자를 골라 다른 글자로 덮어쓰면 길이가 줄어도 친 것이다.
            return previousText.EndsWith(changedText.Substring(sameHeadLength), StringComparison.Ordinal);
        }

        private void CompareText(string changedText)
        {
            string previousText = _previousText;
            _previousText = changedText;
            if (changedText == previousText)
            {
                return;
            }

            if (IsOnlyDeleted(previousText, changedText))
            {
                OnDeleted?.Invoke();
            }
            else
            {
                OnTyped?.Invoke();
            }
        }
    }
}
