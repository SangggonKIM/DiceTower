using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 카메라 위치는 GameFeelService의 흔들림이 쓰므로 여기서는 줌(orthographicSize)과 기울기만 바꾼다.
    public sealed class CameraKickView : MonoBehaviour, ICameraKick
    {
        private const float RestZoom = 1f;
        private const float StopStrength = 0.0005f;

        [SerializeField] private Camera _camera;
        [SerializeField, Min(0f)] private float _zoomDecayPerSecond = 7f;
        [SerializeField, Min(0f)] private float _rollDecayPerSecond = 6f;
        [SerializeField, Min(0f)] private float _rollSwingsPerSecond = 4f;

        private float _restOrthographicSize;
        private float _heldZoom = RestZoom;
        private float _kickZoom;
        private float _rollDegrees;
        private float _rollSeconds;
        private bool _isMoving;
        private Tween _holdTween;

        public void Kick(float zoom, float rollDegrees)
        {
            _kickZoom = Mathf.Max(_kickZoom, zoom);
            if (Mathf.Abs(rollDegrees) > Mathf.Abs(_rollDegrees))
            {
                _rollDegrees = rollDegrees;
                _rollSeconds = 0f;
            }

            _isMoving = true;
        }

        public void HoldZoom(float zoom, float seconds)
        {
            _isMoving = true;
            _holdTween?.Kill();
            _holdTween = DOTween.To(() => _heldZoom, heldZoom => _heldZoom = heldZoom, zoom, seconds).SetEase(Ease.InOutSine);
        }

        private void Awake()
        {
            _restOrthographicSize = _camera.orthographicSize;
        }

        private void LateUpdate()
        {
            if (!_isMoving)
            {
                return;
            }

            float realDeltaTime = Time.unscaledDeltaTime;
            _rollSeconds += realDeltaTime;
            _kickZoom *= Mathf.Exp(-realDeltaTime * _zoomDecayPerSecond);
            _rollDegrees *= Mathf.Exp(-realDeltaTime * _rollDecayPerSecond);
            if (_kickZoom < StopStrength && Mathf.Abs(_rollDegrees) < StopStrength)
            {
                _kickZoom = 0f;
                _rollDegrees = 0f;
                _isMoving = _holdTween.IsActive() || !Mathf.Approximately(_heldZoom, RestZoom);
            }

            _camera.orthographicSize = _restOrthographicSize / (_heldZoom * (1f + _kickZoom));
            float swing = Mathf.Cos(_rollSeconds * _rollSwingsPerSecond * Mathf.PI * 2f);
            _camera.transform.localRotation = Quaternion.Euler(0f, 0f, _rollDegrees * swing);
        }

        private void OnDestroy()
        {
            _holdTween?.Kill();
        }
    }
}
