using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 선물 상자가 들어오고 열려서 아이템을 받고, 그 아이템이 발동하기까지의 소리.
    public sealed class ItemSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _giftEnterSfx;
        [SerializeField] private SfxData _giftOpenSfx;
        [Tooltip("상자에서 빛이 퍼지는 소리의 한 음. 음을 올려 가며 촘촘히 이어 친다.")]
        [SerializeField] private SfxData _giftShineSfx;
        [SerializeField] private SfxData _itemGetSfx;
        [SerializeField] private SfxData _triggerSfx;
        [Tooltip("인벤토리 칸 순서대로 음을 올려서, 함께 발동한 아이템이 서로 다른 소리로 들리게 한다.")]
        [SerializeField] private PitchLadderData _slotLadder;
        [SerializeField] private SfxData _jackpotTriggerSfx;
        [Tooltip("굴림 전체 배율이 이 값 이상이면 큰 발동 소리를 낸다(LUCKY 7, SUPERSTAR, DOUBLE UP 3연속).")]
        [SerializeField, Min(1f)] private float _jackpotMultiplier = 8f;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private ISfxPlayer _sfxPlayer;
        private IDiceTubEntrance _entrance;
        private IGiftBoxEvents _giftBoxes;
        private IItemRewardEvents _rewardEvents;
        private IItemTriggerEvents _triggerEvents;
        private GameState _state;
        private Sequence _shineSequence;

        public void Construct(
            ISfxPlayer sfxPlayer,
            IDiceTubEntrance entrance,
            IGiftBoxEvents giftBoxes,
            IItemRewardEvents rewardEvents,
            IItemTriggerEvents triggerEvents,
            GameState state)
        {
            _sfxPlayer = sfxPlayer;
            _entrance = entrance;
            _giftBoxes = giftBoxes;
            _rewardEvents = rewardEvents;
            _triggerEvents = triggerEvents;
            _state = state;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _entrance.OnDieEntered += PlayWhenGiftEntered;
            _giftBoxes.OnGiftOpened += PlayGiftOpen;
            _rewardEvents.OnRewardShown += PlayItemGet;
            _triggerEvents.OnItemTriggered += PlayTrigger;
        }

        protected override void Unsubscribe()
        {
            _entrance.OnDieEntered -= PlayWhenGiftEntered;
            _giftBoxes.OnGiftOpened -= PlayGiftOpen;
            _rewardEvents.OnRewardShown -= PlayItemGet;
            _triggerEvents.OnItemTriggered -= PlayTrigger;
            _shineSequence?.Kill();
        }

        private void PlayWhenGiftEntered(int dieIndex)
        {
            foreach (int wrappedDieIndex in _giftBoxes.WrappedDieIndices)
            {
                if (wrappedDieIndex == dieIndex)
                {
                    _sfxPlayer.PlaySfx(_giftEnterSfx);
                    return;
                }
            }
        }

        private void PlayGiftOpen(int dieIndex)
        {
            _sfxPlayer.PlaySfx(_giftOpenSfx);
            PlayGiftShine();
        }

        // 배속과 히트스톱에 음 간격이 뭉개지거나 벌어지지 않게 실제 시간으로 친다.
        private void PlayGiftShine()
        {
            GiftShineTimings timings = _syncTimings.GiftShine;
            _shineSequence?.Kill();
            _shineSequence = DOTween.Sequence().SetUpdate(true);
            for (int noteIndex = 0; noteIndex < timings.NoteCount; noteIndex++)
            {
                SfxShape noteShape = timings.ShapeAtNote(noteIndex);
                _shineSequence.InsertCallback(timings.SecondsAtNote(noteIndex), () => _sfxPlayer.PlaySfx(_giftShineSfx, noteShape));
            }
        }

        private void PlayItemGet()
        {
            _sfxPlayer.PlaySfx(_itemGetSfx);
        }

        private void PlayTrigger(ItemTrigger trigger)
        {
            if (trigger.RollMultiplier >= _jackpotMultiplier)
            {
                _sfxPlayer.PlaySfx(_jackpotTriggerSfx);
                return;
            }

            _sfxPlayer.PlaySfx(_triggerSfx, _slotLadder.ShapeAtStep(FindSlot(trigger.Item)));
        }

        private int FindSlot(ItemRow item)
        {
            IReadOnlyList<string> ownedItemIds = _state.ItemIds;
            for (int slot = 0; slot < ownedItemIds.Count; slot++)
            {
                if (ownedItemIds[slot] == item.Id)
                {
                    return slot;
                }
            }

            return 0;
        }
    }
}
