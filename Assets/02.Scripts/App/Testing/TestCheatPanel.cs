using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.App
{
    public sealed class TestCheatPanel : MonoBehaviour
    {
        [SerializeField] private Key _toggleKey = Key.F1;
        [SerializeField] private GameObject _panelRoot;
        [SerializeField] private RectTransform _groupRoot;
        [SerializeField] private TMP_Text _groupTitleTemplate;
        [SerializeField] private RectTransform _buttonGridTemplate;
        [SerializeField] private Button _buttonTemplate;
        [SerializeField] private TMP_InputField _goldInput;
        [SerializeField] private Button _grantGoldButton;

        private ITestGameSession _session;

        public event Action<double> OnGoldRequested;

        public void Construct(ITestGameSession session, IReadOnlyList<TestCheatGroup> groups)
        {
            _session = session;
            foreach (TestCheatGroup group in groups)
            {
                CreateGroup(group);
            }

            _grantGoldButton.onClick.AddListener(RequestTypedGold);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard[_toggleKey].wasPressedThisFrame)
            {
                _panelRoot.SetActive(!_panelRoot.activeSelf);
            }
        }

        private void CreateGroup(TestCheatGroup group)
        {
            TMP_Text title = Instantiate(_groupTitleTemplate, _groupRoot); // allow-instantiate
            title.text = group.Title;
            title.gameObject.SetActive(true);

            RectTransform buttonGrid = Instantiate(_buttonGridTemplate, _groupRoot); // allow-instantiate
            buttonGrid.gameObject.SetActive(true);
            foreach (ITestCheat cheat in group.Cheats)
            {
                CreateButton(cheat, buttonGrid);
            }
        }

        private void CreateButton(ITestCheat cheat, RectTransform buttonGrid)
        {
            Button button = Instantiate(_buttonTemplate, buttonGrid); // allow-instantiate
            button.GetComponentInChildren<TMP_Text>(true).text = cheat.Label;
            button.onClick.AddListener(() => cheat.Apply(_session));
            button.gameObject.SetActive(true);
        }

        private void RequestTypedGold()
        {
            bool isNumber = double.TryParse(_goldInput.text, NumberStyles.Float, CultureInfo.InvariantCulture, out double gold);
            if (!isNumber || gold <= 0 || double.IsInfinity(gold))
            {
                Debug.LogWarning($"추가할 골드는 0보다 큰 숫자여야 합니다(예: 5000, 1e28). 입력: {_goldInput.text}");
                return;
            }

            OnGoldRequested?.Invoke(gold);
        }
    }
}
