using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 도감에 처음 등록되는 아이템의 NEW 도장. 획득 카드 소리(sfx_item_get)와 겹치지 않게 그 타격보다 늦게 찍는다.
    public sealed class ItemNewStampEffects : MonoBehaviour
    {
        [SerializeField] private SfxData _codexNewSfx;
        [SerializeField] private SfxData _itemGetSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private ISfxPlayer _sfxPlayer;
        private Sequence _sequence;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        // 획득 카드가 펼쳐지는 프레임에 부른다.
        public void ScheduleStamp(Action stampNew)
        {
            CancelStamp();
            float stampTime = SfxData.HitSecondsOf(_itemGetSfx) + _syncTimings.CodexNew.SecondsAfterRevealHit;
            _sequence = DOTween.Sequence()
                .SetUpdate(true)
                .InsertSfx(stampTime, _sfxPlayer, _codexNewSfx, _syncTimings.CodexNew.ShapeWithRevealOf(_codexNewSfx))
                .InsertCallback(stampTime, () => stampNew());
        }

        public void CancelStamp()
        {
            _sequence?.Kill();
        }

        private void OnDestroy()
        {
            CancelStamp();
        }
    }
}
