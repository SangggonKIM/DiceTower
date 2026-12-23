using System.Globalization;
using Game.Common;
using Game.Ingame;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 12절 SPEED 토글. 버튼 또는 S키.
    public sealed class GameSpeedToggleView : ViewBase
    {
        private const string LabelPrefix = "SPEED x";
        private const string SpeedPattern = "0.##";
        private const double NormalSpeed = 1;

        [SerializeField] private Button _toggleButton;
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private Color _normalSpeedColor = new Color(0.6f, 0.6f, 0.6f);
        [SerializeField] private Color _fastSpeedColor = new Color(0f, 0.94f, 1f);

        private GameSpeedCycle _gameSpeedCycle;

        public void Construct(GameSpeedCycle gameSpeedCycle)
        {
            _gameSpeedCycle = gameSpeedCycle;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _toggleButton.onClick.AddListener(SelectNextSpeed);
            _gameSpeedCycle.OnSpeedChanged += RenderSpeed;
            RenderSpeed();
        }

        protected override void Unsubscribe()
        {
            _toggleButton.onClick.RemoveListener(SelectNextSpeed);
            _gameSpeedCycle.OnSpeedChanged -= RenderSpeed;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_gameSpeedCycle != null && keyboard != null && keyboard.sKey.wasPressedThisFrame)
            {
                SelectNextSpeed();
            }
        }

        private void SelectNextSpeed()
        {
            _gameSpeedCycle.SelectNextSpeed();
        }

        private void RenderSpeed()
        {
            double speed = _gameSpeedCycle.CurrentSpeed;
            _labelText.text = LabelPrefix + speed.ToString(SpeedPattern, CultureInfo.InvariantCulture);
            _labelText.color = speed > NormalSpeed ? _fastSpeedColor : _normalSpeedColor;
        }
    }
}
