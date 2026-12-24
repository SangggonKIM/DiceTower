using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 최대 레벨 도장. 크게 떠 있다가 내려와 쾅 찍히고, 그 뒤로는 계속 남는다.
    public sealed class MaxStampView : MonoBehaviour
    {
        [SerializeField] private RectTransform _stamp;
        [SerializeField, Min(1f)] private float _startScale = 1.6f;
        [SerializeField, Min(0.01f)] private float _dropSeconds = 0.1f;
        [Tooltip("찍힌 순간 납작해졌다가 돌아온다.")]
        [SerializeField, Range(0.5f, 1f)] private float _pressedScale = 0.9f;
        [SerializeField, Min(0.01f)] private float _settleSeconds = 0.1f;

        private Sequence _stamping;

        public void Show(bool isStamped)
        {
            _stamping?.Kill();
            _stamp.gameObject.SetActive(isStamped);
            _stamp.localScale = Vector3.one;
        }

        public void Stamp(Action onSlammed)
        {
            Show(true);
            _stamp.localScale = Vector3.one * _startScale;
            _stamping = DOTween.Sequence().SetUpdate(true)
                .Append(_stamp.DOScale(_pressedScale, _dropSeconds).SetEase(Ease.InQuad))
                .AppendCallback(() => onSlammed())
                .Append(_stamp.DOScale(1f, _settleSeconds).SetEase(Ease.OutQuad));
        }
    }
}
