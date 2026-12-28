using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // SPEED 버튼의 계기판. 배속 단계마다 눈금 등이 하나씩 더 켜지고, 바늘이 그 등을 지나쳤다가 돌아온다.
    // 제일 빠른 배속에서는 바늘이 떨린다.
    public sealed class SpeedDialView : MonoBehaviour
    {
        private const float FullTurnDegrees = 360f;

        [SerializeField] private Image _needle;
        [Tooltip("왼쪽 끝부터 고른 각도로 돌린 바늘 그림.")]
        [SerializeField] private Sprite[] _needleFrames;
        [Tooltip("첫 그림의 각도. 위가 0도, 오른쪽이 +.")]
        [SerializeField] private float _firstFrameDegrees = -135f;
        [SerializeField, Min(0.1f)] private float _degreesPerFrame = 5f;
        [Tooltip("배속 단계 순서대로. 단계가 더 적으면 남는 등은 끈다.")]
        [SerializeField] private Image[] _lamps;
        [Tooltip("가장 느린 배속은 -, 가장 빠른 배속은 + 이 각도에 놓인다.")]
        [SerializeField, Range(30f, 135f)] private float _edgeDegrees = 120f;
        [SerializeField, Min(0f)] private float _lampRadius = 17f;
        [SerializeField] private Color _unlitTint = new Color(0.32f, 0.26f, 0.3f);

        [Header("바늘")]
        [SerializeField, Min(0.05f)] private float _swingSeconds = 0.45f;
        [SerializeField, Min(0f)] private float _overshoot = 1.6f;
        [SerializeField, Min(0f)] private float _trembleDegrees = 5f;
        [SerializeField, Min(0.1f)] private float _tremblesPerSecond = 9f;

        private Tween _swinging;
        private float _needleDegrees;
        private bool _isFastest;

        // stepColors: 단계마다의 색. 등과 배속 글자가 같은 색을 쓴다.
        public void Render(int stepIndex, int stepCount, Color[] stepColors, bool isAnimated)
        {
            for (int lampIndex = 0; lampIndex < _lamps.Length; lampIndex++)
            {
                Image lamp = _lamps[lampIndex];
                lamp.gameObject.SetActive(lampIndex < stepCount);
                lamp.rectTransform.anchoredPosition = PointAt(DegreesOf(lampIndex, stepCount));
                Color color = stepColors[Mathf.Min(lampIndex, stepColors.Length - 1)];
                lamp.color = lampIndex <= stepIndex ? color : color * _unlitTint;
            }

            _isFastest = stepCount > 1 && stepIndex == stepCount - 1;
            SwingTo(DegreesOf(stepIndex, stepCount), isAnimated);
        }

        private float DegreesOf(int stepIndex, int stepCount)
        {
            return stepCount > 1 ? Mathf.Lerp(-_edgeDegrees, _edgeDegrees, (float)stepIndex / (stepCount - 1)) : -_edgeDegrees;
        }

        private Vector2 PointAt(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * _lampRadius;
        }

        private void SwingTo(float degrees, bool isAnimated)
        {
            _swinging?.Kill();
            if (!isAnimated)
            {
                _needleDegrees = degrees;
                return;
            }

            _swinging = ValueTween.Create(_needleDegrees, degrees, _swingSeconds, needleDegrees => _needleDegrees = needleDegrees)
                .SetEase(Ease.OutBack, _overshoot)
                .SetUpdate(true);
        }

        private void Update()
        {
            float tremble = _isFastest ? Mathf.Sin(Time.unscaledTime * _tremblesPerSecond * FullTurnDegrees * Mathf.Deg2Rad) * _trembleDegrees : 0f;
            int frame = Mathf.RoundToInt((_needleDegrees + tremble - _firstFrameDegrees) / _degreesPerFrame);
            _needle.sprite = _needleFrames[Mathf.Clamp(frame, 0, _needleFrames.Length - 1)];
        }

        private void OnDisable()
        {
            _swinging?.Complete();
        }
    }
}
