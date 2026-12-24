using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class InputFieldFrameView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _inputField;
        [SerializeField] private Sprite _normalFrame;
        [SerializeField] private Sprite _selectedFrame;
        [SerializeField] private Sprite _errorFrame;

        public void ShowNormal()
        {
            ShowFrame(_normalFrame, _selectedFrame);
        }

        // 고치기 전까지는 칸을 다시 선택해도 오류 테두리가 남는다.
        public void ShowError()
        {
            ShowFrame(_errorFrame, _errorFrame);
        }

        private void ShowFrame(Sprite restingFrame, Sprite selectedFrame)
        {
            SpriteState frames = _inputField.spriteState;
            frames.selectedSprite = selectedFrame;
            frames.pressedSprite = selectedFrame;
            _inputField.image.sprite = restingFrame;
            _inputField.spriteState = frames;
        }
    }
}
