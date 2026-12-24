using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 게이지가 전구를 켜며 튀어나오고, 끝나면 작아지며 어두워진다.
    public sealed class GaugeShowMotion : MonoBehaviour
    {
        private const float PeakTimeRatio = 0.6f;

        [SerializeField] private JackpotDialView _dial;
        [SerializeField] private CanvasGroup _brightness;
        [SerializeField, Min(0.01f)] private float _enterSeconds = 0.15f;
        [SerializeField, Min(0.1f)] private float _enterStartScale = 0.7f;
        [SerializeField, Min(0.1f)] private float _enterPeakScale = 1.08f;
        [SerializeField, Min(0.01f)] private float _exitSeconds = 0.15f;
        [SerializeField, Min(0.1f)] private float _exitEndScale = 0.7f;

        private Sequence _moving;

        // 등장하는 동안에는 전구가 가운데부터 켜지는 연출이 게이지만큼 켜진 전구를 대신한다.
        public bool IsEntering { get; private set; }

        public void PlayEntrance()
        {
            Cancel();
            IsEntering = true;
            transform.localScale = Vector3.one * _enterStartScale;
            float peakTime = _enterSeconds * PeakTimeRatio;
            _moving = DOTween.Sequence()
                .Append(transform.DOScale(_enterPeakScale, peakTime).SetEase(Ease.OutQuad))
                .Append(transform.DOScale(1f, _enterSeconds - peakTime).SetEase(Ease.InOutQuad))
                .Insert(0f, ValueTween.Create(0f, 1f, _enterSeconds, _dial.LightBulbsFromCenter))
                .OnComplete(() => IsEntering = false)
                .SetUpdate(true);
        }

        public void PlayExit(Action onHidden)
        {
            Cancel();
            _moving = DOTween.Sequence()
                .Append(transform.DOScale(_exitEndScale, _exitSeconds).SetEase(Ease.InQuad))
                .Join(_brightness.DOFade(0f, _exitSeconds))
                .OnComplete(() => onHidden())
                .SetUpdate(true);
        }

        public void Cancel()
        {
            _moving?.Kill();
            IsEntering = false;
            transform.localScale = Vector3.one;
            _brightness.alpha = 1f;
        }
    }
}
