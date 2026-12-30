using System.Globalization;
using DG.Tweening;
using Game.Common;
using Game.Ingame;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 12절 SPEED 토글. 버튼 또는 S키. 배속은 큰 글자와 계기판 바늘로 보인다.
    public sealed class GameSpeedToggleView : ViewBase
    {
        private const string SpeedPrefix = "x";
        private const string SpeedPattern = "0.##";

        [SerializeField] private Button _toggleButton;
        [SerializeField] private TMP_Text _speedText;
        [SerializeField] private SpeedDialView _dial;
        [Tooltip("느린 배속부터 차례로. 배속 글자와 계기판 눈금 등에 쓴다.")]
        [SerializeField] private Color[] _stepColors;
        [SerializeField, Min(1f)] private float _popScale = 1.35f;
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.4f;

        [Header("소리")]
        [SerializeField] private SfxData _dialSfx;
        [Tooltip("가장 빠른 배속의 음높이. 가장 느린 배속은 1이다.")]
        [SerializeField, Range(0.1f, 3f)] private float _fastestDialPitch = 1.3f;

        private GameSpeedCycle _gameSpeedCycle;
        private ISfxPlayer _sfxPlayer;
        private Tween _popping;

        public void Construct(GameSpeedCycle gameSpeedCycle, ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
            _gameSpeedCycle = gameSpeedCycle;
            CompleteBinding();
        }

        public static string FormatSpeed(double speed)
        {
            return SpeedPrefix + speed.ToString(SpeedPattern, CultureInfo.InvariantCulture);
        }

        protected override void Subscribe()
        {
            _toggleButton.onClick.AddListener(SelectNextSpeed);
            _gameSpeedCycle.OnSpeedChanged += AnimateSpeed;
            RenderSpeed(false);
        }

        protected override void Unsubscribe()
        {
            _toggleButton.onClick.RemoveListener(SelectNextSpeed);
            _gameSpeedCycle.OnSpeedChanged -= AnimateSpeed;
            _popping?.Kill();
            _speedText.transform.localScale = Vector3.one;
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

        private void AnimateSpeed()
        {
            RenderSpeed(true);
            float speedRatio = Mathf.InverseLerp(0f, _gameSpeedCycle.SpeedCount - 1, _gameSpeedCycle.SpeedIndex);
            _sfxPlayer.PlaySfxFromHit(_dialSfx, SfxShape.AtPitch(1f, Mathf.Lerp(1f, _fastestDialPitch, speedRatio)));
            _popping?.Kill();
            _popping = ScalePulse.PlayBounce(_speedText.transform, 1f, _popScale, _popSeconds).SetUpdate(true);
        }

        private void RenderSpeed(bool isAnimated)
        {
            int stepIndex = _gameSpeedCycle.SpeedIndex;
            _speedText.text = FormatSpeed(_gameSpeedCycle.CurrentSpeed);
            _speedText.color = _stepColors[Mathf.Min(stepIndex, _stepColors.Length - 1)];
            _dial.Render(stepIndex, _gameSpeedCycle.SpeedCount, _stepColors, isAnimated);
        }
    }
}
