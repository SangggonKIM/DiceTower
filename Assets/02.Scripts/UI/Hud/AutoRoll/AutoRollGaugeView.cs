using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 다음 자동 굴림까지 차오르는 칸 게이지. 다 차면 물결처럼 번쩍이고, 굴리기 시작하면 빠르게 비워진다.
    public sealed class AutoRollGaugeView : MonoBehaviour
    {
        private const float EmptyFill = 0f;

        [Tooltip("왼쪽부터 차례로.")]
        [SerializeField] private AutoRollGaugeCellView[] _cells;
        [SerializeField, Min(0.01f)] private float _drainSeconds = 0.3f;
        [Tooltip("다 찼을 때 칸이 차례로 튀는 간격.")]
        [SerializeField, Min(0f)] private float _burstStepSeconds = 0.025f;
        [Tooltip("이만큼 찼을 때 비우면 다 찬 것으로 보고 번쩍인다.")]
        [SerializeField, Range(0f, 1f)] private float _burstFill = 0.95f;

        private float _shownFill;
        private Tween _draining;

        public void ShowFill(float fill)
        {
            _draining?.Kill();
            RenderFill(fill);
        }

        public void Drain()
        {
            if (_draining.IsActive() || _shownFill <= EmptyFill)
            {
                return;
            }

            float burstSeconds = 0f;
            if (_shownFill >= _burstFill)
            {
                RenderFill(1f);
                burstSeconds = _burstStepSeconds * _cells.Length;
                for (int cellIndex = 0; cellIndex < _cells.Length; cellIndex++)
                {
                    _cells[cellIndex].Pop(cellIndex * _burstStepSeconds);
                }
            }

            _draining = DOTween.Sequence().SetUpdate(true)
                .AppendInterval(burstSeconds)
                .Append(ValueTween.Create(_shownFill, EmptyFill, _drainSeconds, RenderFill).SetEase(Ease.InOutQuad));
        }

        private void OnDisable()
        {
            _draining?.Kill();
            RenderFill(EmptyFill);
        }

        private void RenderFill(float fill)
        {
            _shownFill = fill;
            for (int cellIndex = 0; cellIndex < _cells.Length; cellIndex++)
            {
                _cells[cellIndex].ShowFill((fill * _cells.Length) - cellIndex);
            }
        }
    }
}
