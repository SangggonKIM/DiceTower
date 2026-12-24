using UnityEngine;

namespace Game.UI
{
    // 버튼의 원래 자리와 크기 위에 자세를 얹는다.
    // 카드 등장·확인 버튼처럼 같은 크기를 바꾸는 다른 연출이나 레이아웃이 값을 새로 쓰면, 그 값을 원래 크기로 보고 다시 얹어서 서로 덮어쓰지 않는다.
    public sealed class PoseOverlay
    {
        private const float SameScale = 0.0001f;
        private const float SamePixels = 0.01f;

        private readonly RectTransform _target;
        private bool _isOverlaid;
        private Vector3 _restScale;
        private Vector2 _restPosition;
        private Vector3 _drawnScale;
        private Vector2 _drawnPosition;

        public PoseOverlay(RectTransform target)
        {
            _target = target;
        }

        // 부모 좌표로 본, 움직이기 전의 버튼 영역.
        public Rect RestRect
        {
            get
            {
                Vector2 drawnOffset = _isOverlaid ? _drawnPosition - _restPosition : Vector2.zero;
                Rect rect = _target.rect;
                rect.position += (Vector2)_target.localPosition - drawnOffset;
                return rect;
            }
        }

        public void Draw(Vector3 scale, float degrees, Vector2 offset)
        {
            RememberRest();
            Quaternion rotation = Quaternion.Euler(0f, 0f, degrees);
            _drawnScale = Vector3.Scale(_restScale, scale);
            _drawnPosition = _restPosition + offset + KeepCenterOffset(rotation);
            _target.localScale = _drawnScale;
            _target.localRotation = rotation;
            _target.anchoredPosition = _drawnPosition;
            _isOverlaid = true;
        }

        public void Remove()
        {
            if (!_isOverlaid)
            {
                return;
            }

            RememberRest();
            _target.localScale = _restScale;
            _target.localRotation = Quaternion.identity;
            _target.anchoredPosition = _restPosition;
            _isOverlaid = false;
        }

        private void RememberRest()
        {
            if (!_isOverlaid || (_target.localScale - _drawnScale).sqrMagnitude > SameScale * SameScale)
            {
                _restScale = _target.localScale;
            }

            if (!_isOverlaid || (_target.anchoredPosition - _drawnPosition).sqrMagnitude > SamePixels * SamePixels)
            {
                _restPosition = _target.anchoredPosition;
            }
        }

        // 피벗이 모서리에 있는 버튼도 가운데를 중심으로 커지고 기울게 한다.
        private Vector2 KeepCenterOffset(Quaternion rotation)
        {
            Vector3 center = _target.rect.center;
            return Vector3.Scale(center, _restScale) - rotation * Vector3.Scale(center, _drawnScale);
        }
    }
}
