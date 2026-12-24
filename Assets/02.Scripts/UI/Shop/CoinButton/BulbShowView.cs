using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 테두리 전구를 켜고 끄는 순서. 배속이나 히트스톱과 상관없이 실제 시간으로 흐른다.
    public sealed class BulbShowView : MonoBehaviour
    {
        [SerializeField] private BulbRingGraphic _ring;
        [Header("흐르는 불빛")]
        [SerializeField, Min(0.02f)] private float _chaseStepSeconds = 0.12f;
        [Tooltip("이만큼을 한 묶음으로 켜고 끈다. 전구 수가 이 값으로 나누어떨어져야 이음매가 없다.")]
        [SerializeField, Min(2)] private int _chaseGroupSize = 4;
        [SerializeField, Min(1)] private int _litPerGroup = 3;
        [Header("번쩍임, 차례로 켜짐")]
        [SerializeField, Min(0.02f)] private float _flashStepSeconds = 0.06f;
        [SerializeField, Min(0.05f)] private float _sweepSeconds = 0.35f;

        private Sequence _show;

        public void Chase()
        {
            int step = 0;
            LightChaseStep(step);
            RestartShow()
                .AppendInterval(_chaseStepSeconds)
                .AppendCallback(() => LightChaseStep(++step))
                .SetLoops(-1);
        }

        public void TurnOff()
        {
            _show?.Kill();
            LightAll(false);
        }

        public void TurnOn()
        {
            _show?.Kill();
            LightAll(true);
        }

        // 켜진 채로 끝난다.
        public void Flash(int flashCount)
        {
            RestartShow();
            for (int flashIndex = 0; flashIndex < flashCount; flashIndex++)
            {
                _show.AppendCallback(() => LightAll(false))
                    .AppendInterval(_flashStepSeconds)
                    .AppendCallback(() => LightAll(true))
                    .AppendInterval(_flashStepSeconds);
            }
        }

        // 왼쪽에서 오른쪽으로 차례로 켜진 뒤 흐르기 시작한다.
        public void SweepOnThenChase()
        {
            LightAll(false);
            RestartShow()
                .Append(ValueTween.Create(0f, 1f, _sweepSeconds, LightUpTo))
                .OnComplete(Chase);
        }

        private void OnDisable()
        {
            _show?.Kill();
        }

        private void LightChaseStep(int step)
        {
            _ring.Light(bulbIndex => (((bulbIndex - step) % _chaseGroupSize) + _chaseGroupSize) % _chaseGroupSize < _litPerGroup);
        }

        private void LightUpTo(float horizontalRatio)
        {
            _ring.Light(bulbIndex => _ring.HorizontalRatioOf(bulbIndex) <= horizontalRatio);
        }

        private void LightAll(bool isLit)
        {
            _ring.Light(bulbIndex => isLit);
        }

        private Sequence RestartShow()
        {
            _show?.Kill();
            _show = DOTween.Sequence().SetUpdate(true);
            return _show;
        }
    }
}
