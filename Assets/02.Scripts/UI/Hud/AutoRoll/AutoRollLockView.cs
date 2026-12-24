using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 해금 전 칩을 막고 있는 자물쇠. 누르면 덜컹거리고, 해금하면 열리며 아래로 떨어져 사라진다.
    public sealed class AutoRollLockView : MonoBehaviour
    {
        [SerializeField] private Image _lock;
        [SerializeField] private Sprite _closedSprite;
        [SerializeField] private Sprite _openSprite;
        [Header("덜컹")]
        [SerializeField, Min(0f)] private float _rattleDegrees = 14f;
        [SerializeField, Min(0.01f)] private float _rattleSeconds = 0.32f;
        [SerializeField, Min(1)] private int _rattleVibrato = 14;
        [Header("해금")]
        [SerializeField, Min(0f)] private float _openHoldSeconds = 0.18f;
        [SerializeField, Min(1f)] private float _openPeakScale = 1.3f;
        [SerializeField, Min(0f)] private float _fallDistance = 90f;
        [SerializeField, Min(0.01f)] private float _fallSeconds = 0.35f;
        [SerializeField] private float _fallDegrees = -70f;

        private Vector2 _restPosition;
        private Sequence _moving;

        public void Show(bool isLocked)
        {
            RestartMove();
            _lock.sprite = _closedSprite;
            _lock.enabled = isLocked;
        }

        public void Rattle()
        {
            RestartMove().Append(_lock.transform.DOPunchRotation(new Vector3(0f, 0f, _rattleDegrees), _rattleSeconds, _rattleVibrato));
        }

        public void Unlock()
        {
            Show(true);
            _lock.sprite = _openSprite;
            RectTransform lockTransform = _lock.rectTransform;
            _moving.Append(ScalePulse.Play(lockTransform, 1f, _openPeakScale, _openHoldSeconds))
                .Append(lockTransform.DOAnchorPosY(_restPosition.y - _fallDistance, _fallSeconds).SetEase(Ease.InBack))
                .Join(lockTransform.DOLocalRotate(new Vector3(0f, 0f, _fallDegrees), _fallSeconds).SetEase(Ease.InQuad))
                .Join(ValueTween.Create(1f, 0f, _fallSeconds, ShowAlpha).SetEase(Ease.InCubic))
                .OnComplete(() => Show(false));
        }

        private void Awake()
        {
            _restPosition = _lock.rectTransform.anchoredPosition;
        }

        private Sequence RestartMove()
        {
            _moving?.Kill();
            _lock.rectTransform.anchoredPosition = _restPosition;
            _lock.transform.localRotation = Quaternion.identity;
            _lock.transform.localScale = Vector3.one;
            ShowAlpha(1f);
            _moving = DOTween.Sequence().SetUpdate(true);
            return _moving;
        }

        private void ShowAlpha(float alpha)
        {
            Color color = _lock.color;
            color.a = alpha;
            _lock.color = color;
        }
    }
}
