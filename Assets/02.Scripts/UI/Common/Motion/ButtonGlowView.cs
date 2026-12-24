using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 마우스가 닿으면 둘레의 빛이 켜져 숨쉬고, 누르면 빛이 번쩍 퍼지며 그림이 하얗게 빛났다가 가라앉는다.
    public sealed class ButtonGlowView : ButtonReactionView
    {
        [SerializeField] private Graphic _halo;
        [Tooltip("그림과 같은 모양의 흰 그림. 누른 순간 위에 덮는다.")]
        [SerializeField] private Graphic _flash;
        [SerializeField, Range(0f, 1f)] private float _restAlpha;
        [SerializeField, Range(0f, 1f)] private float _raisedAlpha = 0.75f;
        [SerializeField, Range(0f, 1f)] private float _dimmestRaisedAlpha = 0.45f;
        [SerializeField, Min(0.01f)] private float _raiseSeconds = 0.14f;
        [SerializeField, Min(0.01f)] private float _breathSeconds = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _flashAlpha = 0.85f;
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.32f;
        [SerializeField, Min(1f)] private float _burstScale = 1.3f;
        [SerializeField, Min(0.01f)] private float _burstSeconds = 0.4f;

        private bool _isRaised;
        private Sequence _glowing;
        private Sequence _bursting;

        protected override void PlayRaise()
        {
            _isRaised = true;
            Breathe();
        }

        protected override void PlayLower()
        {
            _isRaised = false;
            RestartGlow().Append(_halo.DOFade(_restAlpha, _raiseSeconds));
        }

        protected override void PlayPress()
        {
            _halo.color = WithAlpha(_halo.color, 1f);
            _flash.color = WithAlpha(_flash.color, _flashAlpha);
            _halo.rectTransform.localScale = Vector3.one;
            _bursting?.Kill();
            _bursting = DOTween.Sequence()
                .Append(_halo.rectTransform.DOScale(_burstScale, _burstSeconds * 0.3f).SetEase(Ease.OutQuad))
                .Append(_halo.rectTransform.DOScale(1f, _burstSeconds * 0.7f).SetEase(Ease.InOutQuad))
                .Insert(0f, _flash.DOFade(0f, _flashSeconds).SetEase(Ease.OutQuad))
                .SetUpdate(true);
            RestartGlow().AppendInterval(_burstSeconds * 0.5f).AppendCallback(SettleGlow);
        }

        protected override void ReturnToRest()
        {
            _isRaised = false;
            _glowing?.Kill();
            _bursting?.Kill();
            _halo.rectTransform.localScale = Vector3.one;
            _halo.color = WithAlpha(_halo.color, _restAlpha);
            _flash.color = WithAlpha(_flash.color, 0f);
        }

        private void SettleGlow()
        {
            if (_isRaised)
            {
                Breathe();
                return;
            }

            PlayLower();
        }

        private void Breathe()
        {
            RestartGlow()
                .Append(_halo.DOFade(_raisedAlpha, _raiseSeconds))
                .AppendCallback(() => RestartGlow()
                    .Append(_halo.DOFade(_dimmestRaisedAlpha, _breathSeconds).SetEase(Ease.InOutSine))
                    .SetLoops(-1, LoopType.Yoyo));
        }

        private Sequence RestartGlow()
        {
            _glowing?.Kill();
            _glowing = DOTween.Sequence().SetUpdate(true);
            return _glowing;
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}
