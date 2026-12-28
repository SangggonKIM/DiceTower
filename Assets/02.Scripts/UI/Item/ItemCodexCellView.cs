using System;
using System.Linq;
using DG.Tweening;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 도감 카드 한 장. 못 찾은 아이템은 뒷면, 지금 가진 아이템은 금테에 체크 배지가 붙는다.
    // 도감을 다 채우면 눌러서 장착할 수 있고, 고른 카드는 자홍색이다.
    public sealed class ItemCodexCellView : MonoBehaviour, IPointerEnterHandler
    {
        private const float DealStartDegrees = 70f;
        private const float DealStartScale = 0.5f;
        private const float NudgeDegrees = 4f;
        private const float NudgeSeconds = 0.4f;
        private const int NudgeVibrato = 7;
        private const float PickPeakScale = 1.12f;
        private const float PickSeconds = 0.4f;

        [Tooltip("날아오고 뒤집히는 카드 전체. 누를 때의 출렁임은 앞면이 따로 쓴다.")]
        [SerializeField] private RectTransform _card;
        [SerializeField] private Image _face;
        [SerializeField] private Image _back;
        [SerializeField] private Sprite _plainFace;
        [SerializeField] private Sprite _ownedFace;
        [SerializeField] private Sprite _pickedFace;
        [SerializeField] private GameObject _ownedBadge;
        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private Button _pickButton;

        private int _cellIndex;
        private Action<int> _cellPicked;
        private bool _isDiscovered;
        private bool _isSelected;
        private bool _isDealing;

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
            _isDiscovered = isDiscovered;
            _iconImage.sprite = icon;
            _livingIcon.Wake(icon);
            _nameText.text = item.Name;
            _descriptionText.text = KeepWordsWhole(item.Description);
            _face.sprite = ChooseFace(isOwned, isSelected);
            _ownedBadge.SetActive(isOwned);
            _pickButton.interactable = isPickable;
            if (!_isDealing)
            {
                ShowFront(isDiscovered);
                PopWhenPicked(isSelected);
            }

            _isSelected = isSelected;
        }

        public Sequence CreateDeal(Vector3 deckPosition, float travelSeconds, float flipSeconds)
        {
            _isDealing = true;
            _card.DOKill();
            Vector2 deckOffset = _card.parent.InverseTransformPoint(deckPosition) - _card.parent.InverseTransformPoint(_card.parent.position);
            ShowFront(false);
            _card.anchoredPosition = deckOffset;
            _card.localRotation = Quaternion.Euler(0f, 0f, DealStartDegrees);
            _card.localScale = Vector3.zero;
            float halfFlipSeconds = flipSeconds * 0.5f;
            Sequence deal = DOTween.Sequence()
                .Append(_card.DOAnchorPos(Vector2.zero, travelSeconds).SetEase(Ease.OutCubic))
                .Join(_card.DOLocalRotate(Vector3.zero, travelSeconds).SetEase(Ease.OutCubic))
                .Join(_card.DOScale(1f, travelSeconds).From(DealStartScale, false).SetEase(Ease.OutCubic));
            if (_isDiscovered)
            {
                deal.Append(_card.DOScaleX(0f, halfFlipSeconds).SetEase(Ease.InQuad))
                    .AppendCallback(() => ShowFront(true))
                    .Append(_card.DOScaleX(1f, halfFlipSeconds).SetEase(Ease.OutBack));
            }

            return deal.AppendCallback(FinishDeal);
        }

        public void FinishDeal()
        {
            _isDealing = false;
            ReturnToRest();
            ShowFront(_isDiscovered);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_isDealing)
            {
                return;
            }

            _livingIcon.Flare();
            _card.DOKill();
            ReturnToRest();
            _card.DOPunchRotation(new Vector3(0f, 0f, NudgeDegrees), NudgeSeconds, NudgeVibrato).SetUpdate(true);
        }

        private void PopWhenPicked(bool isSelected)
        {
            if (isSelected && !_isSelected)
            {
                _card.DOKill();
                ReturnToRest();
                ScalePulse.PlayBounce(_card, 1f, PickPeakScale, PickSeconds).SetTarget(_card).SetUpdate(true);
            }
        }

        private void ShowFront(bool isFront)
        {
            _face.gameObject.SetActive(isFront);
            _back.enabled = !isFront;
        }

        private Sprite ChooseFace(bool isOwned, bool isSelected)
        {
            if (isSelected)
            {
                return _pickedFace;
            }

            return isOwned ? _ownedFace : _plainFace;
        }

        private void ReturnToRest()
        {
            _card.anchoredPosition = Vector2.zero;
            _card.localRotation = Quaternion.identity;
            _card.localScale = Vector3.one;
        }

        private void PickCell()
        {
            _cellPicked?.Invoke(_cellIndex);
        }

        private void OnDisable()
        {
            _card.DOKill();
            ReturnToRest();
        }

        private void OnDestroy()
        {
            _pickButton.onClick.RemoveListener(PickCell);
        }

        // TMP는 한글을 글자마다 끊어 단어가 두 줄로 갈라진다.
        private static string KeepWordsWhole(string text)
        {
            return string.Join(" ", text.Split(' ').Select(word => $"<nobr>{word}</nobr>"));
        }
    }
}
