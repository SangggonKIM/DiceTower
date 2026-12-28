using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 클리어 통계 한 줄. 튀어나오면서 값이 0부터 끝까지 세어 올라간다.
    public sealed class ClearStatRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _valueText;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.3f;
        [SerializeField, Min(0.01f)] private float _countSeconds = 0.5f;
        [SerializeField, Min(1f)] private float _landedPeakScale = 1.25f;
        [SerializeField, Min(0.01f)] private float _landedSeconds = 0.35f;

        public void Hide()
        {
            transform.localScale = Vector3.zero;
            _valueText.transform.localScale = Vector3.one;
        }

        // describeAt: 센 정도(0~1)에 맞는 글자.
        public Sequence CreateReveal(Func<float, string> describeAt)
        {
            return DOTween.Sequence()
                .Append(transform.DOScale(1f, _popSeconds).SetEase(Ease.OutBack))
                .Join(ValueTween.Create(0f, 1f, _countSeconds, progress => _valueText.text = describeAt(progress)).SetEase(Ease.OutCubic))
                .Append(ScalePulse.PlayBounce(_valueText.transform, 1f, _landedPeakScale, _landedSeconds));
        }
    }
}
