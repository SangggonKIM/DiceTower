using System;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 증강 선택지 카드 한 장. 구독은 AugmentChoiceView가 맡고, 카드는 받은 증강을 그리기만 한다.
    public sealed class AugmentCardView : MonoBehaviour
    {
        private const string NewLabel = "NEW";
        private const string OwnedPrefix = "보유 x";

        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private TMP_Text _stackText;
        [SerializeField] private Button _pickButton;

        private int _choiceIndex;
        private Action<int> _pickAugment;

        public void Bind(int choiceIndex, Action<int> pickAugment)
        {
            _choiceIndex = choiceIndex;
            _pickAugment = pickAugment;
            _pickButton.onClick.AddListener(PickAugment);
        }

        public void Render(AugmentRow augment, Sprite icon, int stackCount, bool isPickable)
        {
            _iconImage.sprite = icon;
            _livingIcon.Wake(icon);
            _nameText.text = augment.Name;
            _descriptionText.text = augment.Description;
            _stackText.text = stackCount == 0 ? NewLabel : OwnedPrefix + stackCount;
            _pickButton.interactable = isPickable;
        }

        private void PickAugment()
        {
            _pickAugment(_choiceIndex);
        }

        private void OnDestroy()
        {
            _pickButton.onClick.RemoveListener(PickAugment);
        }
    }
}
