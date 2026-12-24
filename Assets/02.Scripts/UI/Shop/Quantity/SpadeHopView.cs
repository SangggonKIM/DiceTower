using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 스페이드가 뾰족한 쪽(수량이 바뀌는 방향)으로 움직인다. 마우스가 닿으면 까딱거리고, 누르면 그쪽으로 튀어 나갔다 돌아온다.
    public sealed class SpadeHopView : ButtonReactionView
    {
        [SerializeField] private RectTransform _spade;
        [Tooltip("뾰족한 쪽. 위면 (0, 1), 아래면 (0, -1).")]
        [SerializeField] private Vector2 _tipDirection = Vector2.up;
        [SerializeField] private float _nudgePixels = 5f;
        [SerializeField, Min(0.01f)] private float _nudgeSeconds = 0.28f;
        [SerializeField] private float _hopPixels = 16f;
        [SerializeField, Min(0.01f)] private float _hopSeconds = 0.09f;
        [SerializeField, Min(0.01f)] private float _returnSeconds = 0.45f;

        private bool _isRaised;
        private Sequence _moving;

        protected override void PlayRaise()
        {
            _isRaised = true;
            Nudge();
        }

        protected override void PlayLower()
        {
            _isRaised = false;
            Restart().Append(_spade.DOAnchorPos(Vector2.zero, _nudgeSeconds).SetEase(Ease.OutQuad));
        }

        protected override void PlayPress()
        {
            Restart()
                .Append(_spade.DOAnchorPos(_tipDirection * _hopPixels, _hopSeconds).SetEase(Ease.OutQuad))
                .Append(_spade.DOAnchorPos(Vector2.zero, _returnSeconds).SetEase(Ease.OutBounce))
                .AppendCallback(NudgeAgainIfRaised);
        }

        protected override void ReturnToRest()
        {
            _isRaised = false;
            _moving?.Kill();
            _spade.anchoredPosition = Vector2.zero;
        }

        private void NudgeAgainIfRaised()
        {
            if (_isRaised)
            {
                Nudge();
            }
        }

        private void Nudge()
        {
            Restart()
                .Append(_spade.DOAnchorPos(_tipDirection * _nudgePixels, _nudgeSeconds).SetEase(Ease.OutQuad))
                .Append(_spade.DOAnchorPos(Vector2.zero, _nudgeSeconds).SetEase(Ease.InQuad))
                .SetLoops(-1);
        }

        private Sequence Restart()
        {
            _moving?.Kill();
            _moving = DOTween.Sequence().SetUpdate(true);
            return _moving;
        }
    }
}
