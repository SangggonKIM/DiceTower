using System;
using System.Collections.Generic;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 이 씬의 모든 버튼·토글(꺼져 있는 창 포함)에 움직임을 붙인다. 버튼을 새로 놓아도 따로 연결할 필요가 없다.
    // 실행 중에 만드는 버튼은 이 컴포넌트의 Construct보다 먼저 만들어 두어야 한다.
    public sealed class ButtonMotionPresenter : ViewBase
    {
        [SerializeField] private ButtonFeelData _feelData;
        [Tooltip("자기 연출이 따로 있는 버튼(ROLL 슬롯머신, LOGIN, 게스트 플레이).")]
        [SerializeField] private Button[] _selfMovingButtons = Array.Empty<Button>();

        private readonly List<Action> _unsubscribes = new List<Action>();

        public void Construct()
        {
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            foreach (GameObject rootObject in gameObject.scene.GetRootGameObjects())
            {
                foreach (Button button in rootObject.GetComponentsInChildren<Button>(true))
                {
                    if (Array.IndexOf(_selfMovingButtons, button) < 0 && !button.TryGetComponent(out SelfMovingButton _))
                    {
                        MoveButton(button);
                    }
                }

                foreach (Toggle toggle in rootObject.GetComponentsInChildren<Toggle>(true))
                {
                    MoveToggle(toggle);
                }
            }
        }

        protected override void Unsubscribe()
        {
            foreach (Action unsubscribe in _unsubscribes)
            {
                unsubscribe();
            }

            _unsubscribes.Clear();
        }

        private void MoveButton(Button button)
        {
            ButtonMotionView motionView = FindOrAddMotion(button);
            button.onClick.AddListener(motionView.PlayPress);
            _unsubscribes.Add(() => button.onClick.RemoveListener(motionView.PlayPress));
            if (button.TryGetComponent(out UnaffordablePress unaffordablePress))
            {
                unaffordablePress.OnUnaffordablePressed += motionView.PlayRefusal;
                _unsubscribes.Add(() => unaffordablePress.OnUnaffordablePressed -= motionView.PlayRefusal);
            }
        }

        private void MoveToggle(Toggle toggle)
        {
            ButtonMotionView motionView = FindOrAddMotion(toggle);
            void PlayPress(bool isOn)
            {
                motionView.PlayPress();
            }

            toggle.onValueChanged.AddListener(PlayPress);
            _unsubscribes.Add(() => toggle.onValueChanged.RemoveListener(PlayPress));
        }

        private ButtonMotionView FindOrAddMotion(Selectable selectable)
        {
            if (!selectable.TryGetComponent(out ButtonMotionView motionView))
            {
                motionView = selectable.gameObject.AddComponent<ButtonMotionView>();
                motionView.Construct(selectable, _feelData);
            }

            return motionView;
        }
    }
}
