using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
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
    public sealed class ItemRewardView : ViewBase, IModalScreen
    {
        private const int NoChoice = -1;
        private const float CardPopIntervalSeconds = 0.12f;
        private const float SelectPunchScale = 0.08f;
        private const float SelectPunchSeconds = 0.2f;
        private const string PickHint = "아이템을 고르세요";
        private const string FullPickHint = "인벤토리가 가득 찼습니다. 바꿀 아이템을 고르세요";
        private const string ReplaceHint = "버릴 아이템을 고르세요";

        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private ItemCardView[] _cards;
        [SerializeField] private GameObject _replaceRoot;
        [SerializeField] private ItemSlotView[] _replaceSlots;
        [SerializeField] private Button _discardButton;
        [SerializeField] private TimedStatusText _statusText;

        private ItemManager _itemManager;
        private ClaimItemUseCase _claimItemUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private IItemIconLookup _iconLookup;
        private IRollFlowEvents _rollEvents;
        private IEndingScreen _endingScreen;
        private ItemReward _shownReward;
        private int _selectedChoice = NoChoice;

        public event Action OnClosed;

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

            for (int slot = 0; slot < _replaceSlots.Length; slot++)
            {
                _replaceSlots[slot].Bind(slot, ReplaceSlot, ShowReplaceSlotDescription);
            }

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
            }

            RenderCards(reward, isNewReward);
            RenderReplaceSlots();
        }

        private void RenderCards(ItemReward reward, bool isNewReward)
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
                _cards[cardIndex].Render(item, _iconLookup.FindIcon(item), reward.IsNewByChoice[cardIndex], cardIndex == _selectedChoice, isPickable);
                if (isNewReward)
                {
                    _cards[cardIndex].PlayPop(CardPopIntervalSeconds * cardIndex);
                }
            }
        }

        private void RenderReplaceSlots()
        {
            bool isFull = _itemManager.IsInventoryFull;
            _replaceRoot.SetActive(isFull);
            _discardButton.gameObject.SetActive(isFull);
            _discardButton.interactable = !_saveAfterPurchaseUseCase.IsSaving;
            _hintText.text = ChooseHint();
            if (!isFull)
            {
                return;
            }

            List<ItemRow> ownedItems = _itemManager.ListOwnedItems();
            bool isReplaceable = _selectedChoice != NoChoice && !_saveAfterPurchaseUseCase.IsSaving;
            for (int slot = 0; slot < _replaceSlots.Length; slot++)
            {
                ItemRow owned = slot < ownedItems.Count ? ownedItems[slot] : null;
                _replaceSlots[slot].Render(owned, owned == null ? null : _iconLookup.FindIcon(owned));
                _replaceSlots[slot].SetInteractable(isReplaceable && owned != null);
            }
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
            if (!_itemManager.IsInventoryFull)
            {
                ClaimAndReport(new ItemClaim(choiceIndex, ItemClaim.NoSlot));
                return;
            }

            _selectedChoice = choiceIndex;
            _cards[choiceIndex].transform.DOPunchScale(Vector3.one * SelectPunchScale, SelectPunchSeconds);
            RenderPopup();
        }

        private void ReplaceSlot(int slot)
        {
            if (_selectedChoice != NoChoice)
            {
                ClaimAndReport(new ItemClaim(_selectedChoice, slot));
            }
        }

        private void DiscardReward()
        {
            ClaimAndReport(new ItemClaim(ItemClaim.Discard, ItemClaim.NoSlot));
        }

        private void ShowReplaceSlotDescription(int slot, bool isHovered)
        {
            ItemRow owned = _replaceSlots[slot].Item;
            if (owned == null)
            {
                return;
            }

            _hintText.text = isHovered ? owned.Name + " : " + owned.Description : ChooseHint();
        }

        private void ClaimAndReport(ItemClaim claim)
        {
            ClaimAndReportAsync(claim).Forget();
        }

        private async Task ClaimAndReportAsync(ItemClaim claim)
        {
            ItemClaimResult result = await _claimItemUseCase.ClaimItemAsync(claim, destroyCancellationToken);
            if (result.Status == ItemClaimStatus.ClaimedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }

        private void OnDestroy()
        {
            _discardButton.onClick.RemoveListener(DiscardReward);
        }
    }
}
