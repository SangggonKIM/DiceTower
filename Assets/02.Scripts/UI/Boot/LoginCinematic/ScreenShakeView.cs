using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 로그인 화면 흔들림. UI(오버레이 캔버스)와 배경(월드 스프라이트)이 같은 만큼 움직이도록 카메라는 반대로 옮긴다.
    public sealed class ScreenShakeView : MonoBehaviour
    {
        private const float ReferenceScreenHeight = 1080f;

        [SerializeField] private RectTransform _uiRoot;
        [SerializeField] private Camera _backgroundCamera;
        [Tooltip("뚜껑이 닿을 때 화면이 아래로 밀리는 거리(기준 해상도 px).")]
        [SerializeField] private float _bumpPixels = 2f;
        [SerializeField] private float _bumpSeconds = 0.12f;
        [SerializeField] private float _shakePixels = 9f;
        [SerializeField] private float _shakeSeconds = 0.22f;
        [SerializeField] private float _shakeSwings = 3f;

        private Vector2 _uiRestPosition;
        private Vector3 _cameraRestPosition;

        private void Awake()
        {
            _uiRestPosition = _uiRoot.anchoredPosition;
            _cameraRestPosition = _backgroundCamera.transform.localPosition;
        }

        public Tween CreateBumpDownTween()
        {
            return ValueTween.Create(1f, 0f, _bumpSeconds, remaining => Offset(Vector2.down * (_bumpPixels * remaining))).SetEase(Ease.InQuad);
        }

        public Tween CreateShakeTween()
        {
            return ValueTween.Create(0f, 1f, _shakeSeconds, Shake);
        }

        private void Shake(float progress)
        {
            float swing = progress * _shakeSwings * Mathf.PI * 2f;
            Offset(new Vector2(Mathf.Sin(swing), -Mathf.Cos(swing)) * (_shakePixels * (1f - progress)));
        }

        private void Offset(Vector2 pixels)
        {
            float worldUnitsPerPixel = _backgroundCamera.orthographicSize * 2f / ReferenceScreenHeight;
            _uiRoot.anchoredPosition = _uiRestPosition + pixels;
            _backgroundCamera.transform.localPosition = _cameraRestPosition - (Vector3)(pixels * worldUnitsPerPixel);
        }
    }
}
