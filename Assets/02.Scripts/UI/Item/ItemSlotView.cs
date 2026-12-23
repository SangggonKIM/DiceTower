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

        [SerializeField] private Image _iconImage;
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
            _iconImage.sprite = icon;
            _frameImage.color = hasItem ? _filledFrameColor : _emptyFrameColor;
            ShowCounter(string.Empty);
            ShowProgress(false, 0f);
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
            transform.DOKill(true);
            transform.DOPunchScale(Vector3.one * PulseScale, PulseSeconds, PulseVibrato);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _slotHovered?.Invoke(_slotIndex, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _slotHovered?.Invoke(_slotIndex, false);
        }

        private void ClickSlot()
        {
            _slotClicked?.Invoke(_slotIndex);
        }

        private void OnDestroy()
        {
            transform.DOKill();
            _button.onClick.RemoveListener(ClickSlot);
        }
    }
}
