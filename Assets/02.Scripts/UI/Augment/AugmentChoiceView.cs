using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Common;
using Game.Data;
using Game.Ingame;
using Game.Outgame.Augment;
using Game.Outgame.UserData;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 11절 증강 선택창. 굴림이 끝나 IDLE일 때 선택지가 있으면 열리고, 열려 있는 동안 굴림을 막는다.
    // 엔딩·아이템 획득처럼 순위가 높은 화면이 떠 있으면 닫힐 때까지 기다린다.
    // 이벤트를 계속 받아야 해서 이 오브젝트는 켜 두고 _popupRoot만 켜고 끈다.
    public sealed class AugmentChoiceView : ViewBase, IRollGate, IAugmentChoiceEvents
    {
        private const string TitleLabel = "증강 선택";
        private const string PendingCountPrefix = "  남은 선택 ";

        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private AugmentHandView _hand;
        [SerializeField] private TimedStatusText _statusText;

        private AugmentManager _augmentManager;
        private IAugmentIconLookup _iconLookup;
        private PickAugmentUseCase _pickAugmentUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private IRollFlowEvents _rollEvents;
        private IReadOnlyList<IModalScreen> _screensAbove;
        private AugmentOffer _dealtOffer;

        public event Action OnOpened;

        public bool IsRollBlocked { get; private set; }

        public void Construct(
            AugmentManager augmentManager,
            IAugmentIconLookup iconLookup,
            PickAugmentUseCase pickAugmentUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase,
            IRollFlowEvents rollEvents,
            IReadOnlyList<IModalScreen> screensAbove,
            ISfxPlayer sfxPlayer)
        {
            _screensAbove = screensAbove;
            _augmentManager = augmentManager;
            _iconLookup = iconLookup;
            _pickAugmentUseCase = pickAugmentUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            _rollEvents = rollEvents;
            _hand.Construct(sfxPlayer, _augmentManager.ChoiceCount);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _hand.OnClaimed += PickAugment;
            _augmentManager.OnOfferChanged += RenderPopup;
            _rollEvents.OnPhaseChanged += RenderPopupByPhase;
            _saveAfterPurchaseUseCase.OnSavingChanged += RenderPopupBySaving;
            foreach (IModalScreen screen in _screensAbove)
            {
                screen.OnClosed += RenderPopup;
            }

            RenderPopup();
        }

        protected override void Unsubscribe()
        {
            _hand.OnClaimed -= PickAugment;
            _augmentManager.OnOfferChanged -= RenderPopup;
            _rollEvents.OnPhaseChanged -= RenderPopupByPhase;
            _saveAfterPurchaseUseCase.OnSavingChanged -= RenderPopupBySaving;
            foreach (IModalScreen screen in _screensAbove)
            {
                screen.OnClosed -= RenderPopup;
            }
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
            // 받는 연출 중에는 창을 그대로 두고, 연출이 끝나 증강이 더해질 때 다시 그린다.
            if (_hand.IsClaiming)
            {
                return;
            }

            bool wasOpen = IsRollBlocked;
            AugmentOffer offer = _augmentManager.CurrentOffer;
            IsRollBlocked = offer != null && _rollEvents.Phase == RollPhase.Idle && !IsAnyScreenAboveOpen();
            _popupRoot.SetActive(IsRollBlocked);
            if (!IsRollBlocked)
            {
                _dealtOffer = null;
                _hand.Clear();
                return;
            }

            if (!wasOpen)
            {
                OnOpened?.Invoke();
            }

            _titleText.text = TitleLabel + PendingCountPrefix + _augmentManager.CalculateProgress().PendingPickCount;
            _hand.SetClaimable(!_saveAfterPurchaseUseCase.IsSaving);
            if (_dealtOffer != offer)
            {
                _dealtOffer = offer;
                _hand.Deal(ListOfferedAugments(offer));
            }
        }

        private List<OfferedAugment> ListOfferedAugments(AugmentOffer offer)
        {
            var offeredAugments = new List<OfferedAugment>(offer.Choices.Count);
            foreach (AugmentRow augment in offer.Choices)
            {
                offeredAugments.Add(new OfferedAugment(augment, _iconLookup.FindIcon(augment), _augmentManager.CountStacks(augment.Id)));
            }

            return offeredAugments;
        }

        private bool IsAnyScreenAboveOpen()
        {
            foreach (IModalScreen screen in _screensAbove)
            {
                if (screen.IsRollBlocked)
                {
                    return true;
                }
            }

            return false;
        }

        private void PickAugment(int choiceIndex)
        {
            PickAndReportAsync(choiceIndex).Forget();
        }

        // 받는 연출 중에 다른 저장이 시작됐으면 끝난 뒤에 더한다. 카드는 이미 사라져서 다시 고를 수 없다.
        private async Task PickAndReportAsync(int choiceIndex)
        {
            AugmentPickResult result = await _pickAugmentUseCase.PickAugmentAsync(choiceIndex, destroyCancellationToken);
            while (result.Status == AugmentPickStatus.AlreadySaving)
            {
                await Awaitable.NextFrameAsync(destroyCancellationToken);
                result = await _pickAugmentUseCase.PickAugmentAsync(choiceIndex, destroyCancellationToken);
            }

            if (result.Status == AugmentPickStatus.PickedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }
    }
}
