using System.Globalization;
using Game.Common;
using Game.Ingame;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 12절 AUTO 토글. 버튼 또는 A키. AUTO ROLL 강화를 사기 전에는 잠겨 있다.
    public sealed class AutoRollToggleView : ViewBase
    {
        private const string LockedLabel = "AUTO LOCK";
        private const string DisabledLabel = "AUTO OFF";
        private const string EnabledLabelPrefix = "AUTO ON ";
        private const string IntervalPattern = "0.0";
        private const string SecondsSuffix = "s";

        [SerializeField] private Button _toggleButton;
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private Color _enabledColor = new Color(0.22f, 1f, 0.08f);
        [SerializeField] private Color _disabledColor = new Color(0.6f, 0.6f, 0.6f);

        private IAutoRollToggle _autoRollToggle;

        public void Construct(IAutoRollToggle autoRollToggle)
        {
            _autoRollToggle = autoRollToggle;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _toggleButton.onClick.AddListener(ToggleAutoRoll);
            _autoRollToggle.OnAutoRollChanged += RenderAutoRoll;
            RenderAutoRoll();
        }

        protected override void Unsubscribe()
        {
            _toggleButton.onClick.RemoveListener(ToggleAutoRoll);
            _autoRollToggle.OnAutoRollChanged -= RenderAutoRoll;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_autoRollToggle != null && keyboard != null && keyboard.aKey.wasPressedThisFrame)
            {
                ToggleAutoRoll();
            }
        }

        private void ToggleAutoRoll()
        {
            _autoRollToggle.ToggleEnabled();
        }

        private void RenderAutoRoll()
        {
            _toggleButton.interactable = _autoRollToggle.IsUnlocked;
            _labelText.text = !_autoRollToggle.IsUnlocked ? LockedLabel
                : !_autoRollToggle.IsEnabled ? DisabledLabel
                : EnabledLabelPrefix + _autoRollToggle.IntervalSeconds.ToString(IntervalPattern, CultureInfo.InvariantCulture) + SecondsSuffix;
            _labelText.color = _autoRollToggle.IsUnlocked && _autoRollToggle.IsEnabled ? _enabledColor : _disabledColor;
        }
    }
}
