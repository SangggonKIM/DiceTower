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
        private const float RevealStartScale = 1.3f;
        private const float RevealSeconds = 0.4f;
        private const float StarPeakScale = 1.5f;
        private const float StarSeconds = 0.45f;
        private const float StampStartScale = 1.8f;
        private const float StampSeconds = 0.14f;

        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private Transform _star;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private GameObject _newStamp;
        [SerializeField] private Image _selectionFrame;
        [SerializeField] private Button _pickButton;

        private int _choiceIndex;
        private Action<int> _pickItem;

        public RectTransform IconRect
        {
            get { return _iconImage.rectTransform; }
        }

        public void Bind(int choiceIndex, Action<int> pickItem)
        {
            _choiceIndex = choiceIndex;
            _pickItem = pickItem;
            _pickButton.onClick.AddListener(PickItem);
        }

        public void Render(ItemRow item, Sprite icon, bool isNewStamped, bool isSelected, bool isPickable)
        {
            _iconImage.sprite = icon;
            _livingIcon.Wake(icon);
            _nameText.text = item.Name;
            _descriptionText.text = item.Description;
            _newStamp.SetActive(isNewStamped);
            _selectionFrame.enabled = isSelected;
            _pickButton.interactable = isPickable;
        }

        // 릴에서 멈춘 아이콘을 이어받아 큰 카드가 제 크기로 내려앉는다.
        public void PlayReveal()
        {
            transform.DOKill(true);
            _star.DOKill(true);
            transform.localScale = Vector3.one * RevealStartScale;
            transform.DOScale(Vector3.one, RevealSeconds).SetEase(Ease.OutBack).SetUpdate(true);
            ScalePulse.PlayBounce(_star, 1f, StarPeakScale, StarSeconds).SetTarget(_star).SetUpdate(true);
            _livingIcon.Flare();
        }

        // 도장이 찍히는 프레임에 가장 크게 보였다가 제 크기로 내려앉는다.
        public void StampNew()
        {
            _newStamp.SetActive(true);
            _newStamp.transform.DOKill();
            _newStamp.transform.localScale = Vector3.one * StampStartScale;
            _newStamp.transform.DOScale(Vector3.one, StampSeconds).SetEase(Ease.InQuad).SetUpdate(true);
        }

        public Tween CreateLeaveTween(float seconds)
        {
            return transform.DOScale(Vector3.zero, seconds).SetEase(Ease.InBack);
        }

        private void PickItem()
        {
            _pickItem(_choiceIndex);
        }

        private void OnDestroy()
        {
            transform.DOKill();
            _star.DOKill();
            _newStamp.transform.DOKill();
            _pickButton.onClick.RemoveListener(PickItem);
        }
    }
}
