using System;
using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 전광판 밑에 매달리는 줄 패널 하나. 폭은 글자에 맞춰지고, 자리와 크기는 ScoreBonusStackView가 정한다.
    // 자리 이동은 바깥(_slot), 튀고 흔들리는 움직임은 안쪽(_panel)이 맡아 서로 덮어쓰지 않는다.
    public sealed class ScoreBonusRow : MonoBehaviour, IPoolable
    {
        private const float SidePadding = 14f;
        private const float LabelValueGap = 18f;
        private const float DropSeconds = 0.18f;
        private const float DropOvershoot = 2.2f;
        private const float BounceSeconds = 0.45f;
        private const float WeakBouncePeak = 1.14f;
        private const float StrongBouncePeak = 1.4f;
        private const float ShakeSeconds = 0.4f;
        private const float WeakShakeDegrees = 4f;
        private const float StrongShakeDegrees = 12f;
        private const int ShakeVibrato = 9;
        private const float ShakeElasticity = 0.9f;
        private const float SwayDegrees = 1.3f;
        private const float SwaySeconds = 1.6f;
        private const float FlashAlpha = 0.75f;
        private const float FlashFadeSeconds = 0.2f;
        private const float FoldSeconds = 0.16f;

        [SerializeField] private RectTransform _slot;
        [SerializeField] private RectTransform _panel;
        [Tooltip("패널 가장자리에서 바깥으로 번지는 네온 빛. 줄 색으로 물든다.")]
        [SerializeField] private Image _neonGlow;
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private JigglingText _valueJiggle;
        [SerializeField] private Image _flashImage;

        private Tween _moveTween;
        private Tween _bounceTween;
        private Tween _rotationTween;
        private Tween _flashTween;

        public Vector2 Size
        {
            get { return _slot.rect.size; }
        }

        public void Render(BreakdownLine line)
        {
            _labelText.text = line.Label;
            _labelText.color = line.Color;
            _neonGlow.color = line.Color;
            RenderValue(line.Value);
        }

        public void RenderValue(string value)
        {
            _valueText.text = value;
            float textWidth = _labelText.preferredWidth + LabelValueGap + _valueText.preferredWidth;
            _slot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textWidth + (SidePadding * 2f));
        }

        // strength: 0이면 약하게, 1이면 가장 세게 튄다.
        public void Drop(float fromY, float toY, float scale, float strength)
        {
            // 새 줄은 앞줄 뒤에서 미끄러져 나와야 해서 가장 뒤에 그린다.
            _slot.SetAsFirstSibling();
            _slot.localScale = Vector3.one * scale;
            _slot.anchoredPosition = new Vector2(0f, fromY);
            _moveTween = _slot.DOAnchorPosY(toY, DropSeconds).SetEase(Ease.OutBack, DropOvershoot);
            Bounce(strength);
            Flash();
        }

        public void Bounce(float strength)
        {
            _bounceTween?.Kill();
            _bounceTween = ScalePulse.PlayBounce(_panel, 1f, Mathf.Lerp(WeakBouncePeak, StrongBouncePeak, strength), BounceSeconds);
            Shake(Mathf.Lerp(WeakShakeDegrees, StrongShakeDegrees, strength));
            _valueJiggle.Jiggle(strength);
        }

        public void FoldUp(float toY, Action<ScoreBonusRow> onFinished)
        {
            _moveTween?.Kill();
            _moveTween = _slot.DOAnchorPosY(toY, FoldSeconds).SetEase(Ease.InQuad).OnComplete(() => onFinished(this));
        }

        public void OnRentFromPool()
        {
            _panel.localScale = Vector3.one;
            _panel.localRotation = Quaternion.identity;
        }

        public void OnReturnToPool()
        {
            KillTweens();
        }

        private void Shake(float degrees)
        {
            _rotationTween?.Kill();
            _panel.localRotation = Quaternion.identity;
            float direction = _slot.GetSiblingIndex() % 2 == 0 ? 1f : -1f;
            _rotationTween = _panel.DOPunchRotation(new Vector3(0f, 0f, degrees * direction), ShakeSeconds, ShakeVibrato, ShakeElasticity)
                .OnComplete(() => Sway(direction));
        }

        // 발라트로 카드처럼 다음 굴림까지 천천히 흔들린다.
        private void Sway(float direction)
        {
            _rotationTween = DOVirtual.Float(0f, Mathf.PI * 2f, SwaySeconds, phase => _panel.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase) * SwayDegrees * direction))
                .SetEase(Ease.Linear)
                .SetLoops(-1);
        }

        private void Flash()
        {
            _flashTween?.Kill();
            _flashImage.color = new Color(1f, 1f, 1f, FlashAlpha);
            _flashTween = _flashImage.DOFade(0f, FlashFadeSeconds);
        }

        private void KillTweens()
        {
            _moveTween?.Kill();
            _bounceTween?.Kill();
            _rotationTween?.Kill();
            _flashTween?.Kill();
        }

        private void OnDestroy()
        {
            KillTweens();
        }
    }
}
