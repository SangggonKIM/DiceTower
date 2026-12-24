using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼에 지금 보이는 그림을 따라간다. 눌린 그림이면 윗면에 놓인 글자와 빛도 내려가고, 비활성 그림이면 글자는 흐려지고 빛은 꺼진다.
    public sealed class SpriteSwapButtonFaceView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [Tooltip("글자와 빛이 놓인 윗면.")]
        [SerializeField] private RectTransform _face;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Graphic _light;
        [SerializeField] private float _pressedDrop = 6f;
        [SerializeField] private Color _disabledColor = Color.gray;
        [SerializeField] private float _lightFadeSeconds = 0.25f;

        private Vector2 _restPosition;
        private Color _enabledColor;
        private float _brightness;

        private void Awake()
        {
            _restPosition = _face.anchoredPosition;
            _enabledColor = _label.color;
        }

        private void LateUpdate()
        {
            Sprite shownSprite = _button.image.overrideSprite;
            float drop = shownSprite == _button.spriteState.pressedSprite ? _pressedDrop : 0f;
            bool isDisabled = shownSprite == _button.spriteState.disabledSprite;
            _face.anchoredPosition = _restPosition + Vector2.down * drop;
            _label.color = isDisabled ? _disabledColor : _enabledColor;
            _brightness = Mathf.MoveTowards(_brightness, isDisabled ? 0f : 1f, Time.unscaledDeltaTime / _lightFadeSeconds);
            _light.color = new Color(1f, 1f, 1f, _brightness);
        }
    }
}
