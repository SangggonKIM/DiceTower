using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // GOLD MULT: 금화 한 장이 더미 위에 쌓이고, 더미가 눌리며 스며든다.
    public sealed class CoinStackPropView : UpgradePropView
    {
        [Tooltip("피벗이 바닥이어야 눌릴 때 바닥에 붙어 있다.")]
        [SerializeField] private RectTransform _stack;
        [SerializeField] private Image _newCoin;
        [SerializeField] private float _restingHeight = 6f;
        [SerializeField] private float _startHeight = 34f;
        [SerializeField, Min(0.01f)] private float _dropSeconds = 0.09f;
        [SerializeField, Range(0.5f, 1f)] private float _pressedHeight = 0.8f;
        [SerializeField, Min(0.01f)] private float _pressSeconds = 0.06f;
        [SerializeField, Min(0.01f)] private float _reboundSeconds = 0.12f;

        protected override Sequence CreateReaction()
        {
            _newCoin.enabled = true;
            return DOTween.Sequence()
                .Append(ValueTween.Create(_startHeight, _restingHeight, _dropSeconds, PlaceCoin).SetEase(Ease.InQuad))
                .Append(_stack.DOScaleY(_pressedHeight, _pressSeconds).SetEase(Ease.OutQuad))
                .Append(_stack.DOScaleY(1f, _reboundSeconds).SetEase(Ease.OutBack))
                .Join(ValueTween.Create(_restingHeight, 0f, _reboundSeconds, PlaceCoin))
                .AppendCallback(() => _newCoin.enabled = false);
        }

        protected override void ReturnToRest()
        {
            _newCoin.enabled = false;
            _stack.localScale = Vector3.one;
        }

        private void PlaceCoin(float height)
        {
            _newCoin.rectTransform.anchoredPosition = new Vector2(_newCoin.rectTransform.anchoredPosition.x, height);
        }
    }
}
