using Game.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 증강 카드 위에 떠서 이름, 효과, 지금 보유 수를 보이는 말풍선. 화면 밖으로 나가지 않는다.
    public sealed class AugmentCardTooltipView : NamedTooltipView
    {
        private const string OwnedPrefix = "보유 ";
        private const string OwnedSuffix = "개";

        [SerializeField] private TooltipLookData _look;
        [SerializeField] private TooltipPointerView _pointer;
        [Tooltip("카드 위 가장자리에서 말풍선까지의 거리.")]
        [SerializeField] private float _gap = 58f;
        [SerializeField, Min(0f)] private float _screenMargin = 16f;
        [SerializeField] private Color _textColor = Color.white;
        [SerializeField] private Color _amountColor = Color.yellow;

        public void Show(AugmentRow augment, AugmentCardArt art, int stackCount, RectTransform card, float cardLift)
        {
            string effect = EffectTextHighlighter.Highlight(augment.Description, art.HighlightWords, _amountColor, art.NameColor);
            string owned = OwnedPrefix + EffectTextHighlighter.Paint(stackCount.ToString(), _amountColor) + OwnedSuffix;
            string description = effect + "\n" + owned;
            PopUp(augment.Name, $"<color=#{ColorUtility.ToHtmlStringRGB(_textColor)}>{description}</color>", art.NameColor, _look.Look);
            PlaceAbove(card, cardLift);
            _pointer.PointAt(card);
        }

        private void PlaceAbove(RectTransform card, float cardLift)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(Root);
            Rect screen = ((RectTransform)Root.parent).rect;
            Rect own = Root.rect;
            Vector3 cardTop = card.TransformPoint(new Vector3(card.rect.center.x, card.rect.yMax));
            Vector2 position = (Vector2)Root.parent.InverseTransformPoint(cardTop) + new Vector2(0f, _gap + cardLift);
            position.x = Mathf.Clamp(position.x, screen.xMin + _screenMargin - own.xMin, screen.xMax - _screenMargin - own.xMax);
            position.y = Mathf.Clamp(position.y, screen.yMin + _screenMargin - own.yMin, screen.yMax - _screenMargin - own.yMax);
            Root.localPosition = position;
        }
    }
}
