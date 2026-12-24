using System;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도감 한 칸. 못 찾은 아이템은 검은 실루엣과 ???, 지금 가진 아이템은 금색 테두리.
    // 도감을 다 채우면 눌러서 장착할 수 있고, 고른 칸은 자홍색 테두리.
    public sealed class ItemCodexCellView : MonoBehaviour
    {
        private const string UnknownName = "???";

        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private Image _frameImage;
        [SerializeField] private Button _pickButton;
        [SerializeField] private Color _silhouetteColor = Color.black;
        [SerializeField] private Color _ownedFrameColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color _selectedFrameColor = new Color(1f, 0.17f, 0.84f);
        [SerializeField] private Color _frameColor = new Color(0f, 0.94f, 1f, 0.5f);

        private int _cellIndex;
        private Action<int> _cellPicked;

        public RectTransform IconRect
        {
            get { return _iconImage.rectTransform; }
        }

        public void Bind(int cellIndex, Action<int> cellPicked)
        {
            _cellIndex = cellIndex;
            _cellPicked = cellPicked;
            _pickButton.onClick.AddListener(PickCell);
        }

        public void Render(ItemRow item, Sprite icon, bool isDiscovered, bool isOwned, bool isSelected, bool isPickable)
        {
            _iconImage.sprite = icon;
            _iconImage.color = isDiscovered ? Color.white : _silhouetteColor;
            ShowLiving(icon, isDiscovered);
            _nameText.text = isDiscovered ? item.Name : UnknownName;
            _descriptionText.text = isDiscovered ? item.Description : string.Empty;
            _frameImage.color = ChooseFrameColor(isOwned, isSelected);
            _pickButton.interactable = isPickable;
        }

        private void ShowLiving(Sprite icon, bool isDiscovered)
        {
            if (isDiscovered)
            {
                _livingIcon.Wake(icon);
            }
            else
            {
                _livingIcon.Sleep();
            }
        }

        private Color ChooseFrameColor(bool isOwned, bool isSelected)
        {
            if (isSelected)
            {
                return _selectedFrameColor;
            }

            return isOwned ? _ownedFrameColor : _frameColor;
        }

        private void PickCell()
        {
            _cellPicked?.Invoke(_cellIndex);
        }

        private void OnDestroy()
        {
            _pickButton.onClick.RemoveListener(PickCell);
        }
    }
}
