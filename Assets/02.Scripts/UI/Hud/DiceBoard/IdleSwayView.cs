using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 제자리에서 살랑살랑 떠다닌다. 여러 개를 둘 때는 시간을 서로 다르게 잡아 엇갈리게 한다.
    public sealed class IdleSwayView : MonoBehaviour
    {
        [SerializeField] private RectTransform _target;
        [SerializeField] private float _height = 3f;
        [SerializeField] private float _degrees = 8f;
        [SerializeField, Min(0.1f)] private float _seconds = 1.4f;

        private Sequence _swaying;
        private Vector2 _restPosition;

        private void Awake()
        {
            _restPosition = _target.anchoredPosition;
        }

        private void OnEnable()
        {
            _target.anchoredPosition = _restPosition;
            _target.localRotation = Quaternion.Euler(0f, 0f, -_degrees);
            _swaying = DOTween.Sequence()
                .SetUpdate(true)
                .Append(_target.DOAnchorPosY(_restPosition.y + _height, _seconds).SetEase(Ease.InOutSine))
                .Join(_target.DOLocalRotate(new Vector3(0f, 0f, _degrees), _seconds).SetEase(Ease.InOutSine))
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void OnDisable()
        {
            _swaying?.Kill();
        }
    }
}
