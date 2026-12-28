using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 증강 선택지 카드 한 벌: 나눠 주기 → 고르기(취소·바꾸기) → 받기. 고르는 단계가 아니면 입력을 받지 않는다.
    // 받기 연출이 끝나면 고른 번호만 알리고, 증강을 실제로 더하는 일은 AugmentChoiceView가 한다.
    public sealed class AugmentHandView : MonoBehaviour
    {
        private const int NoChoice = -1;

        [SerializeField] private AugmentCardView _iconCardPrefab;
        [SerializeField] private AugmentPictureCardView _pictureCardPrefab;
        [SerializeField] private AugmentCardArtData _cardArts;
        [SerializeField] private AugmentCardFeelData _feel;
        [SerializeField] private RectTransform _cardParent;
        [SerializeField] private AugmentCardTooltipView _tooltip;
        [SerializeField] private AugmentClaimButtonView _claimButton;
        [Tooltip("누르면 나눠 주는 연출을 건너뛰는 바탕.")]
        [SerializeField] private ClickArea _backdrop;
        [Tooltip("카드가 날아오기 시작하는 자리(화면 오른쪽 위 바깥).")]
        [SerializeField] private RectTransform _deck;
        [Tooltip("받은 카드가 날아가는 자리(보유 증강 술잔).")]
        [SerializeField] private RectTransform _ownedSpot;
        [SerializeField] private SfxData _dealSfx;
        [SerializeField] private SfxData _flipSfx;

        private readonly List<AugmentChoiceSlot> _slots = new List<AugmentChoiceSlot>();
        private ISfxPlayer _sfxPlayer;
        private AugmentHandPhase _phase = AugmentHandPhase.Empty;
        private Sequence _playing;
        private int _selectedIndex = NoChoice;
        private int _describedIndex = NoChoice;
        private bool _isDescribedSelected;

        public event Action<int> OnClaimed;

        public bool IsClaiming
        {
            get { return _phase == AugmentHandPhase.Claiming; }
        }

        public void Construct(ISfxPlayer sfxPlayer, int choiceCount)
        {
            _sfxPlayer = sfxPlayer;
            EnsureSlotCount(choiceCount);
            _claimButton.OnPressed += ClaimSelected;
            _backdrop.OnClicked += SkipDealing;
        }

        public void SetClaimable(bool isClaimable)
        {
            _claimButton.SetPressable(isClaimable);
        }

        public void Deal(IReadOnlyList<OfferedAugment> offeredAugments)
        {
            Clear();
            EnsureSlotCount(offeredAugments.Count);
            for (int slotIndex = 0; slotIndex < offeredAugments.Count; slotIndex++)
            {
                _slots[slotIndex].Render(offeredAugments[slotIndex]);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_cardParent);
            _phase = AugmentHandPhase.Dealing;
            _playing = DOTween.Sequence().SetUpdate(true).OnComplete(BeginChoosing);
            int dealtCount = 0;
            foreach (AugmentPictureCardView card in ListPictureCards())
            {
                float departTime = dealtCount * _feel.DealIntervalSeconds;
                float landTime = departTime + _feel.DealFlySeconds;
                _playing.Insert(departTime, card.CreateDeal(_deck.position));
                _playing.InsertSfx(landTime, _sfxPlayer, _dealSfx);
                _playing.InsertSfx(landTime + (_feel.DealFlipSeconds * 0.5f), _sfxPlayer, _flipSfx);
                dealtCount++;
            }
        }

        public void Clear()
        {
            _playing?.Kill();
            _phase = AugmentHandPhase.Empty;
            _selectedIndex = NoChoice;
            _claimButton.Hide();
            DescribeFocusedCard();
            foreach (AugmentChoiceSlot slot in _slots)
            {
                slot.Hide();
            }
        }

        private void EnsureSlotCount(int choiceCount)
        {
            while (_slots.Count < choiceCount)
            {
                AugmentCardView iconCard = Instantiate(_iconCardPrefab, _cardParent); // allow-instantiate: 선택지 수(테이블 ChoiceCount)만큼 한 번만 만든다
                AugmentPictureCardView pictureCard = Instantiate(_pictureCardPrefab, _cardParent); // allow-instantiate: 위와 같다
                iconCard.Bind(_slots.Count, Claim);
                pictureCard.Bind(_slots.Count, ToggleSelection, DescribeFocusedCard);
                var slot = new AugmentChoiceSlot(iconCard, pictureCard, _cardArts);
                slot.Hide();
                _slots.Add(slot);
            }
        }

        private IEnumerable<AugmentPictureCardView> ListPictureCards()
        {
            foreach (AugmentChoiceSlot slot in _slots)
            {
                if (slot.HasPicture)
                {
                    yield return slot.PictureCard;
                }
            }
        }

        private void SkipDealing()
        {
            if (_phase != AugmentHandPhase.Dealing)
            {
                return;
            }

            _playing.Kill();
            _sfxPlayer.StopSfx(_dealSfx);
            foreach (AugmentPictureCardView card in ListPictureCards())
            {
                card.SettleFaceUp();
            }

            BeginChoosing();
        }

        private void BeginChoosing()
        {
            _phase = AugmentHandPhase.Choosing;
            foreach (AugmentPictureCardView card in ListPictureCards())
            {
                card.AllowChoosing();
            }

            DescribeFocusedCard();
        }

        private void ToggleSelection(int choiceIndex)
        {
            if (_phase == AugmentHandPhase.Dealing)
            {
                SkipDealing();
                return;
            }

            if (_phase != AugmentHandPhase.Choosing)
            {
                return;
            }

            _selectedIndex = _selectedIndex == choiceIndex ? NoChoice : choiceIndex;
            RenderSelection();
        }

        private void RenderSelection()
        {
            bool hasSelection = _selectedIndex != NoChoice;
            for (int slotIndex = 0; slotIndex < _slots.Count; slotIndex++)
            {
                bool isSelected = slotIndex == _selectedIndex;
                _slots[slotIndex].PictureCard.MarkChoice(isSelected, hasSelection && !isSelected);
            }

            if (hasSelection)
            {
                _claimButton.PopOutBeside(_slots[_selectedIndex].PictureCard.Area);
            }
            else
            {
                _claimButton.Hide();
            }

            DescribeFocusedCard();
        }

        // 마우스가 올라간 카드를 먼저, 없으면 고른 카드를 설명한다.
        private void DescribeFocusedCard()
        {
            int focusedIndex = _phase == AugmentHandPhase.Choosing ? FindFocusedIndex() : NoChoice;
            bool isSelected = focusedIndex == _selectedIndex;
            if (focusedIndex == _describedIndex && isSelected == _isDescribedSelected)
            {
                return;
            }

            _describedIndex = focusedIndex;
            _isDescribedSelected = isSelected;
            if (focusedIndex == NoChoice)
            {
                _tooltip.Hide();
                return;
            }

            AugmentPictureCardView card = _slots[focusedIndex].PictureCard;
            _tooltip.Show(card.Offered.Augment, card.Art, card.Offered.StackCount, card.Area, isSelected ? _feel.SelectLift : 0f);
        }

        private int FindFocusedIndex()
        {
            for (int slotIndex = 0; slotIndex < _slots.Count; slotIndex++)
            {
                if (_slots[slotIndex].HasPicture && _slots[slotIndex].PictureCard.IsHovered)
                {
                    return slotIndex;
                }
            }

            return _selectedIndex;
        }

        private void ClaimSelected()
        {
            if (_selectedIndex != NoChoice)
            {
                Claim(_selectedIndex);
            }
        }

        private void Claim(int choiceIndex)
        {
            if (_phase != AugmentHandPhase.Choosing)
            {
                return;
            }

            _phase = AugmentHandPhase.Claiming;
            _claimButton.Hide();
            DescribeFocusedCard();
            _playing = DOTween.Sequence().SetUpdate(true).OnComplete(() => FinishClaiming(choiceIndex));
            for (int slotIndex = 0; slotIndex < _slots.Count; slotIndex++)
            {
                AugmentChoiceSlot slot = _slots[slotIndex];
                if (slot.HasPicture)
                {
                    _playing.Insert(0f, slotIndex == choiceIndex ? slot.PictureCard.CreateClaim(_ownedSpot.position) : slot.PictureCard.CreateDismiss());
                }
            }
        }

        private void FinishClaiming(int choiceIndex)
        {
            Clear();
            OnClaimed?.Invoke(choiceIndex);
        }

        private void OnDestroy()
        {
            _playing?.Kill();
            _claimButton.OnPressed -= ClaimSelected;
            _backdrop.OnClicked -= SkipDealing;
        }
    }
}
