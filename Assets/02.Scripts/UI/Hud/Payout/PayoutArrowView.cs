using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 3절 3↔4 화살표: 정산이 시작되면 동전보다 먼저 오른쪽부터 하나씩 켜지고, 동전이 지나가는 동안 왼쪽으로 불이 흐르다 꺼진다.
    public sealed class PayoutArrowView : ViewBase
    {
        private const float TurnOnGapSeconds = 0.045f;
        private const float TurnOnPulseSeconds = 0.2f;
        private const float FlowCycleSeconds = 0.24f;
        private const float FlowGapSeconds = 0.08f;
        private const float TurnOffSeconds = 0.25f;

        [SerializeField] private Image[] _chevronsLeftToRight;
        [SerializeField] private Color _litColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _dimColor = new Color(0.11f, 0.11f, 0.23f);
        [Tooltip("번 골드가 목표에 가까울수록 이 색으로 켜진다.")]
        [SerializeField] private Color _hotColor = new Color(1f, 0.17f, 0.84f);
        [Tooltip("켜질 때 커지는 배율. 번 골드가 적을 때(x) → 목표에 가까울 때(y).")]
        [SerializeField] private Vector2 _turnOnPeakRatio = new Vector2(1.25f, 1.7f);
        [Tooltip("불이 흐를 때 가장 어두운 순간의 밝기.")]
        [SerializeField, Range(0f, 1f)] private float _flowLowRatio = 0.35f;

        private IPayoutEvents _payoutEvents;
        private Sequence _lightSequence;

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
            TurnOff();
        }

        private void LightArrow(Payout payout)
        {
            TurnOff();
            Color litColor = Color.Lerp(_litColor, _hotColor, payout.Intensity);
            Color lowColor = Color.Lerp(_dimColor, litColor, _flowLowRatio);
            float peakRatio = Mathf.Lerp(_turnOnPeakRatio.x, _turnOnPeakRatio.y, payout.Intensity);
            float flowStartSeconds = _chevronsLeftToRight.Length * TurnOnGapSeconds;
            int flowCount = Mathf.Max(1, Mathf.FloorToInt((payout.Seconds - flowStartSeconds) / FlowCycleSeconds));

            _lightSequence = DOTween.Sequence();
            for (int orderFromRight = 0; orderFromRight < _chevronsLeftToRight.Length; orderFromRight++)
            {
                Image chevron = _chevronsLeftToRight[_chevronsLeftToRight.Length - 1 - orderFromRight];
                float turnOnTime = orderFromRight * TurnOnGapSeconds;
                _lightSequence.InsertCallback(turnOnTime, () => chevron.color = litColor);
                _lightSequence.Insert(turnOnTime, ScalePulse.Play(chevron.rectTransform, 1f, peakRatio, TurnOnPulseSeconds));
                float flowTime = flowStartSeconds + (orderFromRight * FlowGapSeconds);
                Sequence flow = DOTween.Sequence()
                    .AppendCallback(() => chevron.color = litColor)
                    .Append(chevron.DOColor(lowColor, FlowCycleSeconds))
                    .SetLoops(flowCount);
                _lightSequence.Insert(flowTime, flow);
                _lightSequence.Insert(flowTime + (flowCount * FlowCycleSeconds), chevron.DOColor(_dimColor, TurnOffSeconds));
            }

            _lightSequence.OnComplete(TurnOff);
        }

        private void TurnOff()
        {
            _lightSequence?.Kill();
            foreach (Image chevron in _chevronsLeftToRight)
            {
                chevron.color = _dimColor;
                chevron.rectTransform.localScale = Vector3.one;
            }
        }

        private void OnDestroy()
        {
            _lightSequence?.Kill();
        }
    }
}
