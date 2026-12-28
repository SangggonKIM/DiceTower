using System;
using System.Collections.Generic;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 이 씬의 모든 버튼(꺼져 있는 창 포함)에 클릭 소리를 붙인다. 버튼을 새로 놓아도 따로 연결할 필요가 없다.
    // 실행 중에 만드는 버튼은 이 컴포넌트의 Construct보다 먼저 만들어 두어야 한다.
    public sealed class ButtonSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _clickSfx;
        [Tooltip("ConfirmButton이 붙은 버튼(카드 선택, 확정)이 클릭음 대신 내는 소리.")]
        [SerializeField] private SfxData _confirmSfx;
        [Tooltip("골드가 모자란 구매·강화 버튼(UnaffordablePress)을 눌렀을 때.")]
        [SerializeField] private SfxData _errorSfx;
        [Tooltip("누를 때 자기 소리가 따로 나는 버튼(ROLL).")]
        [SerializeField] private Button[] _silentButtons = Array.Empty<Button>();
        [Tooltip("켜고 끌 때 자기 소리가 따로 나는 토글(음소거).")]
        [SerializeField] private Toggle[] _silentToggles = Array.Empty<Toggle>();

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<ConfirmButton> _confirmButtons = new List<ConfirmButton>();
        private readonly List<UnaffordablePress> _unaffordablePresses = new List<UnaffordablePress>();
        private readonly List<Toggle> _toggles = new List<Toggle>();
        private ISfxPlayer _sfxPlayer;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            CollectButtons();
            foreach (Button button in _buttons)
            {
                button.onClick.AddListener(PlayClick);
            }

            foreach (ConfirmButton confirmButton in _confirmButtons)
            {
                confirmButton.OnConfirmed += PlayConfirm;
            }

            foreach (UnaffordablePress unaffordablePress in _unaffordablePresses)
            {
                unaffordablePress.OnUnaffordablePressed += PlayError;
            }

            foreach (Toggle toggle in _toggles)
            {
                toggle.onValueChanged.AddListener(PlayToggleClick);
            }
        }

        protected override void Unsubscribe()
        {
            foreach (Button button in _buttons)
            {
                button.onClick.RemoveListener(PlayClick);
            }

            foreach (ConfirmButton confirmButton in _confirmButtons)
            {
                confirmButton.OnConfirmed -= PlayConfirm;
            }

            foreach (UnaffordablePress unaffordablePress in _unaffordablePresses)
            {
                unaffordablePress.OnUnaffordablePressed -= PlayError;
            }

            foreach (Toggle toggle in _toggles)
            {
                toggle.onValueChanged.RemoveListener(PlayToggleClick);
            }
        }

        private void CollectButtons()
        {
            _buttons.Clear();
            _confirmButtons.Clear();
            _unaffordablePresses.Clear();
            _toggles.Clear();
            foreach (GameObject rootObject in gameObject.scene.GetRootGameObjects())
            {
                _buttons.AddRange(rootObject.GetComponentsInChildren<Button>(true));
                _confirmButtons.AddRange(rootObject.GetComponentsInChildren<ConfirmButton>(true));
                _unaffordablePresses.AddRange(rootObject.GetComponentsInChildren<UnaffordablePress>(true));
                _toggles.AddRange(rootObject.GetComponentsInChildren<Toggle>(true));
            }

            _buttons.RemoveAll(button => Array.IndexOf(_silentButtons, button) >= 0 || button.TryGetComponent(out ConfirmButton _));
            _toggles.RemoveAll(toggle => Array.IndexOf(_silentToggles, toggle) >= 0);
        }

        private void PlayClick()
        {
            _sfxPlayer.PlaySfx(_clickSfx);
        }

        private void PlayConfirm()
        {
            _sfxPlayer.PlaySfx(_confirmSfx);
        }

        private void PlayError()
        {
            _sfxPlayer.PlaySfx(_errorSfx);
        }

        private void PlayToggleClick(bool isOn)
        {
            PlayClick();
        }
    }
}
