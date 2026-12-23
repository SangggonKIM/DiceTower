using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 3절 3↔4 화살표: PAYOUT 동안 오른쪽에서 왼쪽으로 불이 흐른다(프로토타입 chev 0.45초 주기, 0.15초 간격).
    public sealed class PayoutArrowView : ViewBase
    {
        private const float CycleSeconds = 0.45f;
        private const float StepDelaySeconds = 0.15f;

        [SerializeField] private Image[] _chevronsLeftToRight;
        [SerializeField] private Color _litColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _dimColor = new Color(0.11f, 0.11f, 0.23f);

        private IPayoutEvents _payoutEvents;
        private Sequence _flowSequence;

        public void Construct(IPayoutEvents payoutEvents)
        {
            _payoutEvents = payoutEvents;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _payoutEvents.OnPayoutStarted += LightArrow;
        }

        protected override void Unsubscribe()
        {
            _payoutEvents.OnPayoutStarted -= LightArrow;
            StopFlow();
        }

        private void LightArrow(double gold, float durationSeconds)
        {
            StopFlow();
            int cycleCount = Mathf.Max(1, Mathf.CeilToInt(durationSeconds / CycleSeconds));
            _flowSequence = DOTween.Sequence();
            int lastIndex = _chevronsLeftToRight.Length - 1;
            for (int chevronIndex = lastIndex; chevronIndex >= 0; chevronIndex--)
            {
                Image chevron = _chevronsLeftToRight[chevronIndex];
                float delay = (lastIndex - chevronIndex) * StepDelaySeconds;
                Sequence chevronCycle = DOTween.Sequence()
                    .AppendCallback(() => chevron.color = _litColor)
                    .Append(chevron.DOColor(_dimColor, CycleSeconds))
                    .SetLoops(cycleCount);
                _flowSequence.Insert(delay, chevronCycle);
            }

            _flowSequence.OnComplete(StopFlow);
        }

        private void StopFlow()
        {
            _flowSequence?.Kill();
            foreach (Image chevron in _chevronsLeftToRight)
            {
                chevron.color = _dimColor;
            }
        }

        private void OnDestroy()
        {
            _flowSequence?.Kill();
        }
    }
}
