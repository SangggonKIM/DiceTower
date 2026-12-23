using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 가득 찬 인벤토리에서 아이템을 바꾸거나 새 아이템을 버리는 연출. 획득 카드와 도감이 같이 쓴다.
    // 새 카드가 칸에 꽂히는 프레임이 sfx_item_swap의 타격이고, 다 보여 준 뒤에 onFinished를 불러 실제로 바꾼다.
    public sealed class ItemSwapEffects : MonoBehaviour
    {
        private const float LeaveSeconds = 0.18f;
        private const float SeatPunchScale = 0.35f;
        private const float SeatPunchSeconds = 0.2f;
        private const int SeatPunchVibrato = 6;

        [SerializeField] private SfxData _swapSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;
        [SerializeField] private Image _flyingIcon;

        private ISfxPlayer _sfxPlayer;
        private Sequence _sequence;
        private Action _onFinished;

        public bool IsPlaying
        {
            get { return _sequence != null; }
        }

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
            _flyingIcon.enabled = false;
        }

        public void PlaySwap(ItemSlotView slot, RectTransform newIcon, Sprite newIconSprite, Action onFinished)
        {
            ItemSwapTimings timings = _syncTimings.ItemSwap;
            float seatTime = SfxData.HitSecondsOf(_swapSfx);
            float leaveTime = Mathf.Min(timings.OldCardLeaveSeconds, seatTime);
            Sequence sequence = Begin(onFinished);
            sequence.InsertSfx(seatTime, _sfxPlayer, _swapSfx);
            sequence.Insert(leaveTime, slot.CreateIconLeaveTween(LeaveSeconds));
            sequence.InsertCallback(leaveTime, () => ShowFlyingIcon(newIcon, newIconSprite));
            sequence.Insert(leaveTime, CreateFlightTween(newIcon, slot.IconRect, seatTime - leaveTime));
            sequence.InsertCallback(seatTime, () => SeatNewIcon(slot, newIconSprite));
            sequence.Insert(seatTime, slot.transform.DOPunchScale(Vector3.one * SeatPunchScale, SeatPunchSeconds, SeatPunchVibrato));
            sequence.InsertCallback(seatTime + timings.SeatedHoldSeconds, Finish);
        }

        public void PlayDiscard(IReadOnlyList<ItemCardView> discardedCards, Action onFinished)
        {
            ItemSwapTimings timings = _syncTimings.ItemSwap;
            Sequence sequence = Begin(onFinished);
            sequence.InsertCallback(0f, () => _sfxPlayer.PlaySfx(_swapSfx, SfxShape.Original, timings.DiscardSpan));
            foreach (ItemCardView card in discardedCards)
            {
                sequence.Insert(timings.OldCardLeaveSeconds, card.CreateLeaveTween(LeaveSeconds));
            }

            sequence.InsertCallback(timings.DiscardEndSeconds, Finish);
        }

        // 창이 닫혀 볼 수 없게 되면 남은 소리를 끊고 바로 바꾼다.
        public void Skip()
        {
            if (!IsPlaying)
            {
                return;
            }

            _sfxPlayer.StopSfx(_swapSfx);
            Finish();
        }

        private Sequence Begin(Action onFinished)
        {
            Skip();
            _onFinished = onFinished;
            _sequence = DOTween.Sequence().SetUpdate(true);
            return _sequence;
        }

        private void Finish()
        {
            Sequence finishedSequence = _sequence;
            Action onFinished = _onFinished;
            _sequence = null;
            _onFinished = null;
            _flyingIcon.enabled = false;
            finishedSequence.Kill();
            onFinished();
        }

        private void ShowFlyingIcon(RectTransform newIcon, Sprite newIconSprite)
        {
            _flyingIcon.sprite = newIconSprite;
            _flyingIcon.enabled = true;
            MatchFlyingIcon(newIcon, newIcon, 0f);
        }

        private Tween CreateFlightTween(RectTransform from, RectTransform to, float seconds)
        {
            return ValueTween.Create(0f, 1f, seconds, progress => MatchFlyingIcon(from, to, progress)).SetEase(Ease.InQuad);
        }

        private void MatchFlyingIcon(RectTransform from, RectTransform to, float progress)
        {
            _flyingIcon.rectTransform.position = Vector3.Lerp(from.position, to.position, progress);
            _flyingIcon.rectTransform.sizeDelta = Vector2.Lerp(from.rect.size, to.rect.size, progress);
        }

        private void SeatNewIcon(ItemSlotView slot, Sprite newIconSprite)
        {
            _flyingIcon.enabled = false;
            slot.ShowIcon(newIconSprite);
        }

        private void OnDestroy()
        {
            if (IsPlaying)
            {
                _sequence.Kill();
                _sfxPlayer.StopSfx(_swapSfx);
            }
        }
    }
}
