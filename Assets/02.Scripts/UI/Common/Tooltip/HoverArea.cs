using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    // 마우스가 올라와 있는지 알리는 투명한 영역. 레이캐스트를 받는 그림과 같은 오브젝트에 붙인다.
    public sealed class HoverArea : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action OnHoverChanged;

        public bool IsHovered { get; private set; }

        public RectTransform Rect
        {
            get { return (RectTransform)transform; }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ChangeHover(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ChangeHover(false);
        }

        // 꺼지는 순간에는 OnPointerExit이 오지 않는다.
        private void OnDisable()
        {
            ChangeHover(false);
        }

        private void ChangeHover(bool isHovered)
        {
            if (IsHovered == isHovered)
            {
                return;
            }

            IsHovered = isHovered;
            OnHoverChanged?.Invoke();
        }
    }
}
