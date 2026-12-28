using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Common;
using Game.Data;
using Game.Ingame;
using Game.Outgame.Item;
using Game.Outgame.UserData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 19-2절 아이템 획득 카드. 선물 상자가 열린 굴림이 끝나 IDLE이 되면 뜨고, 고를 때까지 굴림을 막는다.
    // 인벤토리가 가득 차면 카드를 고른 뒤 바꿀 칸을 고르거나 포기한다.
    // 이벤트를 계속 받아야 해서 이 오브젝트는 켜 두고 _popupRoot만 켜고 끈다.
    public sealed class ItemRewardView : ViewBase, IModalScreen, IItemRewardEvents
    {
        private const int NoChoice = -1;
        private const string PickHint = "아이템을 고르세요";
        private const string FullPickHint = "인벤토리가 가득 찼습니다. 바꿀 아이템을 고르세요";
        private const string ReplaceHint = "버릴 아이템을 고르세요";

        [SerializeField] private GameObject _popupRoot;
        [Tooltip("뽑기 연출이 끝나야 보이는 것(안내, 카드, 바꿀 칸, 포기).")]
        [SerializeField] private CanvasGroup _choiceGroup;
        [SerializeField] private RectTransform _cardRow;
        [SerializeField] private LootShowView _lootShow;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private ItemCardView[] _cards;
        [SerializeField] private ItemReplaceRowView _replaceRow;
        [SerializeField] private Button _discardButton;
        [SerializeField] private TimedStatusText _statusText;
        [SerializeField] private ItemSwapEffects _swapEffects;
        [SerializeField] private ItemNewStampEffects _newStampEffects;

        private ItemManager _itemManager;
        private ClaimItemUseCase _claimItemUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private IItemIconLookup _iconLookup;
        private IRollFlowEvents _rollEvents;
        private IEndingScreen _endingScreen;
        private ItemReward _shownReward;
        private int _selectedChoice = NoChoice;
        private bool _isClaiming;
        private bool _isNewStamped;

        public event Action OnClosed;

        public event Action OnRewardShown;

        public bool IsRollBlocked
        {
            get { return _itemManager.CurrentReward != null && _rollEvents.Phase == RollPhase.Idle && !_endingScreen.IsRollBlocked; }
        }

        public void Construct(
            ItemManager itemManager,
            ClaimItemUseCase claimItemUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase,
            IItemIconLookup iconLookup,
            IRollFlowEvents rollEvents,
            IEndingScreen endingScreen)
        {
            _itemManager = itemManager;
            _claimItemUseCase = claimItemUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            _iconLookup = iconLookup;
            _rollEvents = rollEvents;
            _endingScreen = endingScreen;
            BindButtons();
            _popupRoot.SetActive(false);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _itemManager.OnRewardChanged += RenderPopup;
            _rollEvents.OnPhaseChanged += RenderPopupByPhase;
            _saveAfterPurchaseUseCase.OnSavingChanged += RenderPopupBySaving;
            _endingScreen.OnEndingOpened += RenderPopup;
            _endingScreen.OnClosed += RenderPopup;
            RenderPopup();
        }

        protected override void Unsubscribe()
        {
            _itemManager.OnRewardChanged -= RenderPopup;
            _rollEvents.OnPhaseChanged -= RenderPopupByPhase;
            _saveAfterPurchaseUseCase.OnSavingChanged -= RenderPopupBySaving;
            _endingScreen.OnEndingOpened -= RenderPopup;
            _endingScreen.OnClosed -= RenderPopup;
        }

        private void BindButtons()
        {
            for (int cardIndex = 0; cardIndex < _cards.Length; cardIndex++)
            {
                _cards[cardIndex].Bind(cardIndex, SelectChoice);
            }

            _replaceRow.Bind(ReplaceSlot, ShowReplaceSlotDescription);

            _discardButton.onClick.AddListener(DiscardReward);
        }

        private void RenderPopupByPhase(RollPhase phase)
        {
            RenderPopup();
        }

        private void RenderPopupBySaving(bool isSaving)
        {
            RenderPopup();
        }

        private void RenderPopup()
        {
            bool wasOpen = _popupRoot.activeSelf;
            bool isOpen = IsRollBlocked;
            _popupRoot.SetActive(isOpen);
            if (!isOpen)
            {
                _shownReward = null;
                _lootShow.Stop();
                _newStampEffects.CancelStamp();
                if (wasOpen)
                {
                    OnClosed?.Invoke();
                }

                return;
            }

            ItemReward reward = _itemManager.CurrentReward;
            bool isNewReward = reward != _shownReward;
            if (isNewReward)
            {
                _shownReward = reward;
                _selectedChoice = NoChoice;
                _isNewStamped = false;
            }

            RenderCards(reward);
            RenderReplaceSlots();
            if (isNewReward)
            {
                DrawReward(reward);
            }
        }

        private void DrawReward(ItemReward reward)
        {
            _newStampEffects.CancelStamp();
            _choiceGroup.alpha = 0f;
            _choiceGroup.blocksRaycasts = false;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_cardRow);

            var stopIcons = new List<Sprite>(reward.Choices.Count);
            var stopPlaces = new List<RectTransform>(reward.Choices.Count);
            for (int cardIndex = 0; cardIndex < reward.Choices.Count; cardIndex++)
            {
                stopIcons.Add(_iconLookup.FindIcon(reward.Choices[cardIndex]));
                stopPlaces.Add(_cards[cardIndex].IconRect);
            }

            var draw = new LootDraw(stopIcons, stopPlaces, ListAllIcons(), !_itemManager.IsInventoryFull);
            _lootShow.Play(draw, () => RevealCards(reward), () => _choiceGroup.blocksRaycasts = true);
        }

        private List<Sprite> ListAllIcons()
        {
            var icons = new List<Sprite>(_itemManager.AllItems.Count);
            foreach (ItemRow item in _itemManager.AllItems)
            {
                icons.Add(_iconLookup.FindIcon(item));
            }

            return icons;
        }

        private void RevealCards(ItemReward reward)
        {
            _choiceGroup.alpha = 1f;
            OnRewardShown?.Invoke();
            ScheduleNewStamp(reward);
            foreach (ItemCardView card in ListShownCards())
            {
                card.PlayReveal();
            }
        }

        private void ScheduleNewStamp(ItemReward reward)
        {
            if (HasNewChoice(reward))
            {
                _newStampEffects.ScheduleStamp(() => StampNewCards(reward));
            }
        }

        private static bool HasNewChoice(ItemReward reward)
        {
            foreach (bool isNew in reward.IsNewByChoice)
            {
                if (isNew)
                {
                    return true;
                }
            }

            return false;
        }

        private void StampNewCards(ItemReward reward)
        {
            _isNewStamped = true;
            for (int cardIndex = 0; cardIndex < _cards.Length && cardIndex < reward.Choices.Count; cardIndex++)
            {
                if (reward.IsNewByChoice[cardIndex])
                {
                    _cards[cardIndex].StampNew();
                }
            }
        }

        private void RenderCards(ItemReward reward)
        {
            bool isPickable = !_saveAfterPurchaseUseCase.IsSaving;
            for (int cardIndex = 0; cardIndex < _cards.Length; cardIndex++)
            {
                bool hasChoice = cardIndex < reward.Choices.Count;
                _cards[cardIndex].gameObject.SetActive(hasChoice);
                if (!hasChoice)
                {
                    continue;
                }

                ItemRow item = reward.Choices[cardIndex];
                _cards[cardIndex].Render(item, _iconLookup.FindIcon(item), _isNewStamped && reward.IsNewByChoice[cardIndex], cardIndex == _selectedChoice, isPickable);
            }
        }

        private void RenderReplaceSlots()
        {
            bool isFull = _itemManager.IsInventoryFull;
            _replaceRow.gameObject.SetActive(isFull);
            _discardButton.gameObject.SetActive(isFull);
            _discardButton.interactable = !_saveAfterPurchaseUseCase.IsSaving;
            _hintText.text = ChooseHint();
            if (!isFull)
            {
                return;
            }

            bool isReplaceable = _selectedChoice != NoChoice && !_saveAfterPurchaseUseCase.IsSaving;
            _replaceRow.Render(_itemManager.ListOwnedItems(), _iconLookup, isReplaceable);
        }

        private string ChooseHint()
        {
            if (!_itemManager.IsInventoryFull)
            {
                return PickHint;
            }

            return _selectedChoice == NoChoice ? FullPickHint : ReplaceHint;
        }

        private void SelectChoice(int choiceIndex)
        {
            if (_isClaiming)
            {
                return;
            }

            if (!_itemManager.IsInventoryFull)
            {
                _isClaiming = true;
                ClaimAfterPulseAsync(new ItemClaim(choiceIndex, ItemClaim.NoSlot)).Forget();
                return;
            }

            _selectedChoice = choiceIndex;
            RenderPopup();
        }

        private void ReplaceSlot(int slot)
        {
            if (_selectedChoice == NoChoice || _isClaiming)
            {
                return;
            }

            _isClaiming = true;
            var claim = new ItemClaim(_selectedChoice, slot);
            Sprite newIcon = _iconLookup.FindIcon(_shownReward.Choices[_selectedChoice]);
            _swapEffects.PlaySwap(_replaceRow.GetSlot(slot), _cards[_selectedChoice].IconRect, newIcon, () => ClaimAndReportAsync(claim).Forget());
        }

        private void DiscardReward()
        {
            if (_isClaiming)
            {
                return;
            }

            _isClaiming = true;
            var claim = new ItemClaim(ItemClaim.Discard, ItemClaim.NoSlot);
            _swapEffects.PlayDiscard(ListShownCards(), () => ClaimAndReportAsync(claim).Forget());
        }

        private List<ItemCardView> ListShownCards()
        {
            var shownCards = new List<ItemCardView>(_cards.Length);
            foreach (ItemCardView card in _cards)
            {
                if (card.gameObject.activeSelf)
                {
                    shownCards.Add(card);
                }
            }

            return shownCards;
        }

        private void ShowReplaceSlotDescription(int slot, bool isHovered)
        {
            ItemRow owned = _replaceRow.FindItem(slot);
            if (owned == null)
            {
                return;
            }

            _hintText.text = isHovered ? owned.Name + " : " + owned.Description : ChooseHint();
        }

        // 고르면 창이 바로 닫히므로, 누른 버튼이 커졌다 돌아올 시간을 준 뒤에 처리한다.
        private async Task ClaimAfterPulseAsync(ItemClaim claim)
        {
            await Awaitable.WaitForSecondsAsync(ConfirmButton.PulseSeconds, destroyCancellationToken);
            await ClaimAndReportAsync(claim);
        }

        private async Task ClaimAndReportAsync(ItemClaim claim)
        {
            _isClaiming = false;
            ItemClaimResult result = await _claimItemUseCase.ClaimItemAsync(claim, destroyCancellationToken);
            if (result.Status == ItemClaimStatus.ClaimedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
                return;
            }

            if (result.Status != ItemClaimStatus.Claimed)
            {
                ShowRewardAgain();
            }
        }

        // 연출로는 이미 빠지거나 꽂힌 카드를 실제로 바꾸지 못했으면 카드를 처음부터 다시 펼친다.
        private void ShowRewardAgain()
        {
            _shownReward = null;
            RenderPopup();
        }

        private void OnDestroy()
        {
            _discardButton.onClick.RemoveListener(DiscardReward);
        }
    }
}
