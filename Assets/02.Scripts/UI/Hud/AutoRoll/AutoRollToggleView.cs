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
        [SerializeField] private Button _toggleButton;
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private Color _enabledColor = new Color(0.22f, 1f, 0.08f);
        [SerializeField] private Color _disabledColor = new Color(0.6f, 0.6f, 0.6f);
        [SerializeField] private Image _lamp;
        [SerializeField] private Sprite _litLampSprite;
        [SerializeField] private Sprite _unlitLampSprite;
        [SerializeField] private AutoRollChipView _chip;
        [SerializeField] private AutoRollGaugeView _gauge;
        [SerializeField] private AutoRollLockView _lock;
        [Header("소리 (비워 두면 내지 않는다)")]
        [SerializeField] private SfxData _toggleSfx;
        [SerializeField, Range(0f, 1f)] private float _toggleVolume = 0.4f;
        [SerializeField] private SfxData _lockRattleSfx;
        [SerializeField] private SfxData _unlockSfx;

        private IAutoRollToggle _autoRollToggle;
        private ISfxPlayer _sfxPlayer;
        private bool _wasUnlocked;
        private bool _hasPlayedUnlock;

        public void Construct(IAutoRollToggle autoRollToggle, ISfxPlayer sfxPlayer)
        {
            _autoRollToggle = autoRollToggle;
            _sfxPlayer = sfxPlayer;
            CompleteBinding();
        }

        // 불러온 상태는 연출 없이 바로 보인다.
        protected override void Subscribe()
        {
            _toggleButton.onClick.AddListener(ToggleAutoRoll);
            _autoRollToggle.OnAutoRollChanged += RenderChange;
            _wasUnlocked = _autoRollToggle.IsUnlocked;
            _lock.Show(!_wasUnlocked);
            RenderSwitch(false);
        }

        protected override void Unsubscribe()
        {
            _toggleButton.onClick.RemoveListener(ToggleAutoRoll);
            _autoRollToggle.OnAutoRollChanged -= RenderChange;
        }

        private void Update()
        {
            if (_autoRollToggle == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.aKey.wasPressedThisFrame)
            {
                ToggleAutoRoll();
            }

            RenderCountdown();
        }

        private void ToggleAutoRoll()
        {
            if (!_autoRollToggle.IsUnlocked)
            {
                _lock.Rattle();
                PlaySfx(_lockRattleSfx, 1f);
                return;
            }

            _autoRollToggle.ToggleEnabled();
            PlaySfx(_toggleSfx, _toggleVolume);
        }

        private void RenderChange()
        {
            bool isUnlocked = _autoRollToggle.IsUnlocked;
            if (_wasUnlocked != isUnlocked)
            {
                _wasUnlocked = isUnlocked;
                RenderLock(isUnlocked);
            }

            RenderSwitch(true);
        }

        private void RenderLock(bool isUnlocked)
        {
            if (!isUnlocked || _hasPlayedUnlock)
            {
                _lock.Show(!isUnlocked);
                return;
            }

            _hasPlayedUnlock = true;
            _lock.Unlock();
            PlaySfx(_unlockSfx, 1f);
        }

        private void RenderSwitch(bool isAnimated)
        {
            bool isEnabled = _autoRollToggle.IsEnabled;
            _labelText.color = isEnabled ? _enabledColor : _disabledColor;
            _lamp.sprite = isEnabled ? _litLampSprite : _unlitLampSprite;
            _chip.ShowEnabled(isEnabled, !_autoRollToggle.IsUnlocked, isAnimated);
        }

        private void RenderCountdown()
        {
            if (_autoRollToggle.IsEnabled)
            {
                _chip.ShowSeconds(_autoRollToggle.RemainingSeconds, _autoRollToggle.IsCountingDown);
            }

            if (_autoRollToggle.IsCountingDown)
            {
                _gauge.ShowFill(1f - (_autoRollToggle.RemainingSeconds / _autoRollToggle.IntervalSeconds));
            }
            else
            {
                _gauge.Drain();
            }
        }

        private void PlaySfx(SfxData sfx, float volumeScale)
        {
            if (sfx != null)
            {
                _sfxPlayer.PlaySfx(sfx, new SfxShape(volumeScale, 1f));
            }
        }
    }
}
