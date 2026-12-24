using System;
using DG.Tweening;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 인벤토리 칸 하나. 구독은 상위 View가 맡고, 칸은 받은 아이템을 그리고 클릭·호버만 알린다.
    public sealed class ItemSlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float PulseScale = 0.35f;
        private const float PulseSeconds = 0.35f;
        private const int PulseVibrato = 6;
        private const float LeaveDropRatio = 0.8f;

        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private Image _frameImage;
        [SerializeField] private TMP_Text _counterText;
        [SerializeField] private Image _progressFill;
        [SerializeField] private Button _button;
        [SerializeField] private Color _filledFrameColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color _emptyFrameColor = new Color(1f, 1f, 1f, 0.25f);

        private int _slotIndex;
        private Action<int> _slotClicked;
        private Action<int, bool> _slotHovered;

        public ItemRow Item { get; private set; }

        public RectTransform IconRect
        {
            get { return _iconImage.rectTransform; }
        }

        public void Bind(int slotIndex, Action<int> slotClicked, Action<int, bool> slotHovered)
        {
            _slotIndex = slotIndex;
            _slotClicked = slotClicked;
            _slotHovered = slotHovered;
            _button.onClick.AddListener(ClickSlot);
        }

        public void Render(ItemRow item, Sprite icon)
        {
            Item = item;
            bool hasItem = item != null;
            _iconImage.enabled = hasItem;
            ShowIcon(icon);
            _frameImage.color = hasItem ? _filledFrameColor : _emptyFrameColor;
            ShowCounter(string.Empty);
            ShowProgress(false, 0f);
        }

        public void ShowIcon(Sprite icon)
        {
            _iconImage.sprite = icon;
            _livingIcon.Wake(icon);
            PlaceIcon(0f);
        }

        // 아래로 떨어지며 사라진다. 다음 ShowIcon에서 제자리로 돌아온다.
        public Tween CreateIconLeaveTween(float seconds)
        {
            return ValueTween.Create(0f, 1f, seconds, PlaceIcon).SetEase(Ease.InQuad);
        }

        public void ShowCounter(string counter)
        {
            _counterText.text = counter;
        }

        public void ShowProgress(bool isVisible, float progress)
        {
            _progressFill.enabled = isVisible;
            _progressFill.fillAmount = progress;
        }

        public void SetInteractable(bool isInteractable)
        {
            _button.interactable = isInteractable;
        }

        public void Pulse()
        {
            _livingIcon.Flare();
            transform.DOKill(true);
            transform.DOPunchScale(Vector3.one * PulseScale, PulseSeconds, PulseVibrato);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _livingIcon.Flare();
            _slotHovered?.Invoke(_slotIndex, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _slotHovered?.Invoke(_slotIndex, false);
        }

        private void PlaceIcon(float leftRatio)
        {
            _iconImage.rectTransform.anchoredPosition = Vector2.down * (_iconImage.rectTransform.rect.height * LeaveDropRatio * leftRatio);
            _iconImage.color = new Color(1f, 1f, 1f, 1f - leftRatio);
        }

        private void ClickSlot()
        {
            _slotClicked?.Invoke(_slotIndex);
        }

        // 창이 닫히며 연출이 끊겨도 다음에 열릴 때 제 크기로 보이게 한다.
        private void OnDisable()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
        }

        private void OnDestroy()
        {
            transform.DOKill();
            _button.onClick.RemoveListener(ClickSlot);
        }
    }
}
