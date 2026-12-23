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
        [Tooltip("누를 때 자기 소리가 따로 나는 버튼(ROLL).")]
        [SerializeField] private Button[] _silentButtons = Array.Empty<Button>();

        private readonly List<Button> _buttons = new List<Button>();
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

            foreach (Toggle toggle in _toggles)
            {
                toggle.onValueChanged.RemoveListener(PlayToggleClick);
            }
        }

        private void CollectButtons()
        {
            _buttons.Clear();
            _toggles.Clear();
            foreach (GameObject rootObject in gameObject.scene.GetRootGameObjects())
            {
                _buttons.AddRange(rootObject.GetComponentsInChildren<Button>(true));
                _toggles.AddRange(rootObject.GetComponentsInChildren<Toggle>(true));
            }

            _buttons.RemoveAll(button => Array.IndexOf(_silentButtons, button) >= 0);
        }

        private void PlayClick()
        {
            _sfxPlayer.PlaySfx(_clickSfx);
        }

        private void PlayToggleClick(bool isOn)
        {
            PlayClick();
        }
    }
}
