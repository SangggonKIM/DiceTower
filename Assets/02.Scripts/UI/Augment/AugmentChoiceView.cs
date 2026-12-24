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
        [SerializeField] private AugmentCardView _cardPrefab;
        [SerializeField] private Transform _cardParent;
        [SerializeField] private TimedStatusText _statusText;

        private readonly List<AugmentCardView> _cards = new List<AugmentCardView>();
        private AugmentManager _augmentManager;
        private IAugmentIconLookup _iconLookup;
        private PickAugmentUseCase _pickAugmentUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private IRollFlowEvents _rollEvents;
        private IReadOnlyList<IModalScreen> _screensAbove;
        private bool _isPicking;

        public event Action OnOpened;

        public bool IsRollBlocked { get; private set; }

        public void Construct(
            AugmentManager augmentManager,
            IAugmentIconLookup iconLookup,
            PickAugmentUseCase pickAugmentUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase,
            IRollFlowEvents rollEvents,
            IReadOnlyList<IModalScreen> screensAbove)
        {
            _screensAbove = screensAbove;
            _augmentManager = augmentManager;
            _iconLookup = iconLookup;
            _pickAugmentUseCase = pickAugmentUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            _rollEvents = rollEvents;
            EnsureCardCount(_augmentManager.ChoiceCount);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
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
            bool wasOpen = IsRollBlocked;
            AugmentOffer offer = _augmentManager.CurrentOffer;
            IsRollBlocked = offer != null && _rollEvents.Phase == RollPhase.Idle && !IsAnyScreenAboveOpen();
            _popupRoot.SetActive(IsRollBlocked);
            if (!IsRollBlocked)
            {
                return;
            }

            if (!wasOpen)
            {
                OnOpened?.Invoke();
            }

            _titleText.text = TitleLabel + PendingCountPrefix + _augmentManager.CalculateProgress().PendingPickCount;
            EnsureCardCount(offer.Choices.Count);
            bool isPickable = !_saveAfterPurchaseUseCase.IsSaving;
            for (int cardIndex = 0; cardIndex < _cards.Count; cardIndex++)
            {
                bool hasChoice = cardIndex < offer.Choices.Count;
                _cards[cardIndex].gameObject.SetActive(hasChoice);
                if (hasChoice)
                {
                    AugmentRow augment = offer.Choices[cardIndex];
                    _cards[cardIndex].Render(augment, _iconLookup.FindIcon(augment), _augmentManager.CountStacks(augment.Id), isPickable);
                }
            }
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

        private void EnsureCardCount(int choiceCount)
        {
            while (_cards.Count < choiceCount)
            {
                AugmentCardView card = Instantiate(_cardPrefab, _cardParent); // allow-instantiate: 선택지 수(테이블 ChoiceCount)만큼 한 번만 만든다
                card.Bind(_cards.Count, PickAugment);
                _cards.Add(card);
            }
        }

        private void PickAugment(int choiceIndex)
        {
            PickAndReportAsync(choiceIndex).Forget();
        }

        // 고르면 창이 바로 닫히므로, 고른 카드가 커졌다 돌아올 시간을 준 뒤에 처리한다.
        private async Task PickAndReportAsync(int choiceIndex)
        {
            if (_isPicking)
            {
                return;
            }

            _isPicking = true;
            await Awaitable.WaitForSecondsAsync(ConfirmButton.PulseSeconds, destroyCancellationToken);
            _isPicking = false;
            AugmentPickResult result = await _pickAugmentUseCase.PickAugmentAsync(choiceIndex, destroyCancellationToken);
            if (result.Status == AugmentPickStatus.PickedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }
    }
}
