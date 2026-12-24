using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 칩 그림만 시계 방향으로 돌리고 위에 얹은 글자는 바로 세워 둔다. 마우스가 닿으면 한 칸, 누르면 크게 돈다.
    public sealed class ChipSpinView : ButtonReactionView
    {
        [SerializeField] private RectTransform _chip;
        [Tooltip("칩에 고르게 놓인 블록 하나만큼의 각도. 이 배수에서 멈추면 처음과 같은 그림이다.")]
        [SerializeField] private float _blockDegrees = 45f;
        [SerializeField, Min(0.01f)] private float _raiseSeconds = 0.35f;
        [SerializeField, Min(1)] private int _pressTurns = 2;
        [SerializeField, Min(0.01f)] private float _pressSeconds = 0.85f;

        private float _clockwiseDegrees;
        private float _targetDegrees;
        private Tween _spinning;

        protected override void PlayRaise()
        {
            if (!_spinning.IsActive())
            {
                SpinClockwise(_blockDegrees, _raiseSeconds, Ease.OutBack);
            }
        }

        protected override void PlayLower()
        {
        }

        protected override void PlayPress()
        {
            SpinClockwise(_pressTurns * 360f, _pressSeconds, Ease.OutCubic);
        }

        protected override void ReturnToRest()
        {
            _spinning?.Kill();
            _targetDegrees = 0f;
            DrawChip(0f);
        }

        // 도는 중에 다시 누르면 지금 각도에서 이어서 더 돈다. 연타해도 남은 바퀴가 쌓이지 않게 지금 각도부터 센다.
        private void SpinClockwise(float degrees, float seconds, Ease ease)
        {
            _spinning?.Kill();
            float blocks = Mathf.Ceil((_clockwiseDegrees + degrees) / _blockDegrees - 0.01f);
            _targetDegrees = Mathf.Max(_targetDegrees, blocks * _blockDegrees);
            _spinning = ValueTween.Create(_clockwiseDegrees, _targetDegrees, seconds, DrawChip).SetEase(ease).SetUpdate(true).OnComplete(Rewind);
        }

        private void Rewind()
        {
            _targetDegrees = 0f;
            DrawChip(0f);
        }

        private void DrawChip(float clockwiseDegrees)
        {
            _clockwiseDegrees = clockwiseDegrees;
            _chip.localRotation = Quaternion.Euler(0f, 0f, -clockwiseDegrees);
        }
    }
}
