using System;
using Game.Outgame.Upgrade;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 살 수 있는 만큼 한 번에 올리는 명패. 몇 레벨이 오르는지는 UpgradeRowView가 커서에 가리지 않는 숫자판 옆에 보여 준다.
    public sealed class MaxUpgradeButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _button;
        [SerializeField] private UnaffordablePress _unaffordablePress;
        [SerializeField] private Image _plaque;
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private Sprite _affordableSprite;
        [SerializeField] private Sprite _hoveredSprite;
        [SerializeField] private Sprite _unaffordableSprite;
        [SerializeField] private Color _affordableTextColor = Color.yellow;
        [SerializeField] private Color _unaffordableTextColor = Color.gray;

        private UpgradeQuote _maxQuote;

        public event Action OnPressed;

        public event Action OnUnaffordablePressed;

        public event Action OnHoverChanged;

        public bool IsHovered { get; private set; }

        public void Render(UpgradeQuote maxQuote)
        {
            _maxQuote = maxQuote;
            _button.interactable = maxQuote.CanPurchase;
            _unaffordablePress.IsUnaffordable = !maxQuote.IsMaxLevel && !maxQuote.CanAfford;
            ShowPlaque();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ShowHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ShowHovered(false);
        }

        private void Awake()
        {
            _button.onClick.AddListener(ReportPressed);
            _unaffordablePress.OnUnaffordablePressed += ReportUnaffordablePressed;
        }

        // 꺼지는 순간에는 OnPointerExit이 오지 않는다.
        private void OnDisable()
        {
            IsHovered = false;
            ShowPlaque();
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(ReportPressed);
            _unaffordablePress.OnUnaffordablePressed -= ReportUnaffordablePressed;
        }

        private void ShowHovered(bool isHovered)
        {
            IsHovered = isHovered;
            ShowPlaque();
            OnHoverChanged?.Invoke();
        }

        private void ShowPlaque()
        {
            bool canPurchase = _maxQuote.CanPurchase;
            _plaque.sprite = !canPurchase ? _unaffordableSprite : IsHovered ? _hoveredSprite : _affordableSprite;
            _labelText.color = canPurchase ? _affordableTextColor : _unaffordableTextColor;
        }

        private void ReportPressed()
        {
            OnPressed?.Invoke();
        }

        private void ReportUnaffordablePressed()
        {
            OnUnaffordablePressed?.Invoke();
        }
    }
}
