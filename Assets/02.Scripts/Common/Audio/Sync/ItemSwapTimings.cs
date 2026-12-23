using System;
using UnityEngine;

namespace Game.Common
{
    // 새 카드가 꽂히는 시점은 sfx_item_swap의 타격이다. 나머지 시각은 클립 시작 기준.
    [Serializable]
    public sealed class ItemSwapTimings
    {
        [SerializeField, Min(0f)] private float _oldCardLeaveSeconds = 0.2f;
        [Tooltip("새 카드가 꽂힌 모습을 보여 준 뒤 창을 닫을 때까지.")]
        [SerializeField, Min(0f)] private float _seatedHoldSeconds = 0.2f;
        [Tooltip("버리기에서는 꽂히는 소리가 나기 전에 줄여서 끝낸다.")]
        [SerializeField, Min(0f)] private float _discardFadeStartSeconds = 0.45f;
        [SerializeField, Min(0f)] private float _discardEndSeconds = 0.485f;

        public float OldCardLeaveSeconds
        {
            get { return _oldCardLeaveSeconds; }
        }

        public float SeatedHoldSeconds
        {
            get { return _seatedHoldSeconds; }
        }

        public float DiscardEndSeconds
        {
            get { return _discardEndSeconds; }
        }

        public SfxSpan DiscardSpan
        {
            get { return new SfxSpan(0f, _discardFadeStartSeconds, _discardEndSeconds); }
        }
    }
}
