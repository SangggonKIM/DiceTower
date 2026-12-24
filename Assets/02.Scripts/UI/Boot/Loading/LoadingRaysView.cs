using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // LOADING 글자를 훑고 가는 물결이 머리 위를 지날 때마다, 글자 밑의 빛살이 차례로 밝아지며 바깥으로 뻗는다.
    public sealed class LoadingRaysView : MonoBehaviour
    {
        [SerializeField] private Graphic[] _rays;
        [Tooltip("빛살이 부챗살처럼 뻗어 나오는 중심(이 오브젝트 기준 px).")]
        [SerializeField] private Vector2 _fanCenter = new Vector2(0f, 440f);
        [Tooltip("가장 밝을 때 바깥으로 나가는 거리(기준 해상도 px).")]
        [SerializeField] private float _reach = 12f;
        [SerializeField, Range(0f, 1f)] private float _restAlpha = 0.25f;
        [Tooltip("글자 물결(TextSwayView)의 Sway Seconds와 같게 둔다.")]
        [SerializeField, Min(0.1f)] private float _sweepSeconds = 1.5f;
        [Tooltip("글자 물결(TextSwayView)의 Wave Length와 같게 둔다.")]
        [SerializeField, Min(1f)] private float _waveLength = 1200f;

        private Vector2[] _restPositions;
        private Tween _sweeping;

        private void Awake()
        {
            _restPositions = new Vector2[_rays.Length];
            for (int rayIndex = 0; rayIndex < _rays.Length; rayIndex++)
            {
                _restPositions[rayIndex] = _rays[rayIndex].rectTransform.anchoredPosition;
            }
        }

        private void OnEnable()
        {
            _sweeping = ValueTween.Create(0f, 1f, _sweepSeconds, LightRays).SetLoops(-1);
        }

        private void OnDisable()
        {
            _sweeping.Kill();
        }

        private void LightRays(float progress)
        {
            for (int rayIndex = 0; rayIndex < _rays.Length; rayIndex++)
            {
                Vector2 restPosition = _restPositions[rayIndex];
                float wave = Mathf.Sin((progress - (restPosition.x / _waveLength)) * Mathf.PI * 2f);
                float brightness = Mathf.Max(0f, wave);
                Vector2 outward = (restPosition - _fanCenter).normalized;

                Graphic ray = _rays[rayIndex];
                ray.rectTransform.anchoredPosition = PixelGrid.Snap(restPosition + (outward * _reach * brightness));
                Color color = ray.color;
                color.a = Mathf.Lerp(_restAlpha, 1f, brightness);
                ray.color = color;
            }
        }
    }
}
