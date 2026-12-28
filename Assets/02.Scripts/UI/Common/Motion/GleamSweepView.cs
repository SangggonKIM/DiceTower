using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 금속과 카드 위를 비스듬한 빛 한 줄기가 왼쪽에서 오른쪽으로 스쳐 간다. 넘치는 부분은 부모의 RectMask2D가 가린다.
    public sealed class GleamSweepView : MonoBehaviour
    {
        [SerializeField] private Image _gleam;
        [Tooltip("가운데에서 빛이 나타나고 사라지는 곳까지의 거리.")]
        [SerializeField, Min(1f)] private float _reach = 60f;
        [SerializeField, Min(0.01f)] private float _sweepSeconds = 0.45f;
        [SerializeField, Min(0f)] private float _gapSeconds = 4f;
        [Tooltip("나란히 놓인 것들이 차례로 빛나게 시작을 늦춘다.")]
        [SerializeField, Min(0f)] private float _firstDelaySeconds;

        private float _elapsedSeconds;

        public void Sweep()
        {
            _elapsedSeconds = 0f;
        }

        private void OnEnable()
        {
            _elapsedSeconds = -_firstDelaySeconds;
            _gleam.enabled = false;
        }

        private void Update()
        {
            _elapsedSeconds += Time.unscaledDeltaTime;
            if (_elapsedSeconds > _sweepSeconds + _gapSeconds)
            {
                _elapsedSeconds = 0f;
            }

            float progress = _elapsedSeconds / _sweepSeconds;
            bool isSweeping = progress >= 0f && progress <= 1f;
            _gleam.enabled = isSweeping;
            if (isSweeping)
            {
                _gleam.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-_reach, _reach, progress), 0f);
            }
        }
    }
}
