using UnityEngine;

namespace Game.UI
{
    // 정해진 자리에 떠서 꼬리로 대상을 가리키는 말풍선(마일스톤 상자, 술잔).
    public sealed class PointedTooltipView : NamedTooltipView
    {
        [SerializeField] private TooltipPointerView _pointer;
        [SerializeField] private TooltipLookData _look;

        public void Show(string shownName, string description, Color lightColor, RectTransform target)
        {
            PopUp(shownName, description, lightColor, _look.Look);
            _pointer.PointAt(target);
        }
    }
}
