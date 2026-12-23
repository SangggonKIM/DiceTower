using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도감 한 칸. 못 찾은 아이템은 검은 실루엣과 ???, 지금 가진 아이템은 금색 테두리.
    public sealed class ItemCodexCellView : MonoBehaviour
    {
        private const string UnknownName = "???";

        [SerializeField] private Image _iconImage;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private Image _frameImage;
        [SerializeField] private Color _silhouetteColor = Color.black;
        [SerializeField] private Color _ownedFrameColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color _frameColor = new Color(0f, 0.94f, 1f, 0.5f);

        public void Render(ItemRow item, Sprite icon, bool isDiscovered, bool isOwned)
        {
            _iconImage.sprite = icon;
            _iconImage.color = isDiscovered ? Color.white : _silhouetteColor;
            _nameText.text = isDiscovered ? item.Name : UnknownName;
            _descriptionText.text = isDiscovered ? item.Description : string.Empty;
            _frameImage.color = isOwned ? _ownedFrameColor : _frameColor;
        }
    }
}
