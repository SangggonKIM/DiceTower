using System;
using DG.Tweening;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 아이템 획득 카드 한 장. 구독은 ItemRewardView가 맡고, 카드는 받은 아이템을 그리기만 한다.
    public sealed class ItemCardView : MonoBehaviour
    {
        private const float PopStartScale = 0.3f;
        private const float PopSeconds = 0.4f;
        private const float IconSpinSeconds = 0.5f;

        [SerializeField] private Image _iconImage;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private GameObject _newStamp;
        [SerializeField] private Image _selectionFrame;
        [SerializeField] private Button _pickButton;

        private int _choiceIndex;
        private Action<int> _pickItem;

        public void Bind(int choiceIndex, Action<int> pickItem)
        {
            _choiceIndex = choiceIndex;
            _pickItem = pickItem;
            _pickButton.onClick.AddListener(PickItem);
        }

        public void Render(ItemRow item, Sprite icon, bool isNew, bool isSelected, bool isPickable)
        {
            _iconImage.sprite = icon;
            _nameText.text = item.Name;
            _descriptionText.text = item.Description;
            _newStamp.SetActive(isNew);
            _selectionFrame.enabled = isSelected;
            _pickButton.interactable = isPickable;
        }

        public void PlayPop(float delaySeconds)
        {
            transform.DOKill(true);
            _iconImage.transform.DOKill(true);
            transform.localScale = Vector3.one * PopStartScale;
            transform.DOScale(Vector3.one, PopSeconds).SetDelay(delaySeconds).SetEase(Ease.OutBack);
            _iconImage.transform
                .DORotate(new Vector3(0f, 360f, 0f), IconSpinSeconds, RotateMode.FastBeyond360)
                .SetDelay(delaySeconds)
                .SetEase(Ease.OutCubic);
        }

        private void PickItem()
        {
            _pickItem(_choiceIndex);
        }

        private void OnDestroy()
        {
            transform.DOKill();
            _iconImage.transform.DOKill();
            _pickButton.onClick.RemoveListener(PickItem);
        }
    }
}
