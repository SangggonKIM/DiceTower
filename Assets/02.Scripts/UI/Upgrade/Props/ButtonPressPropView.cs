using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // AUTO ROLL: 손가락이 내려와 초록 버튼을 누른다.
    public sealed class ButtonPressPropView : UpgradePropView
    {
        [SerializeField] private RectTransform _hand;
        [SerializeField] private Image _button;
        [SerializeField] private Sprite _raisedSprite;
        [SerializeField] private Sprite _pressedSprite;
        [SerializeField] private float _restHeight;
        [SerializeField] private float _windUpHeight = 4f;
        [SerializeField] private float _pressedHeight = -10f;
        [SerializeField, Min(0.01f)] private float _pressSeconds = 0.07f;
        [SerializeField, Min(0f)] private float _holdSeconds = 0.08f;
        [SerializeField, Min(0.01f)] private float _releaseSeconds = 0.12f;

        protected override Sequence CreateReaction()
        {
            return DOTween.Sequence()
                .Append(ValueTween.Create(_windUpHeight, _pressedHeight, _pressSeconds, PlaceHand).SetEase(Ease.InQuad))
                .AppendCallback(() => _button.sprite = _pressedSprite)
                .AppendInterval(_holdSeconds)
                .AppendCallback(() => _button.sprite = _raisedSprite)
                .Append(ValueTween.Create(_pressedHeight, _restHeight, _releaseSeconds, PlaceHand).SetEase(Ease.OutBack));
        }

        protected override void ReturnToRest()
        {
            PlaceHand(_restHeight);
            _button.sprite = _raisedSprite;
        }

        private void PlaceHand(float height)
        {
            _hand.anchoredPosition = new Vector2(_hand.anchoredPosition.x, height);
        }
    }
}
