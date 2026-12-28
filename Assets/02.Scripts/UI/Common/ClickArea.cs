using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    // 버튼이 아닌 넓은 바탕의 클릭을 알린다. 버튼 움직임과 클릭음은 붙지 않는다.
    public sealed class ClickArea : MonoBehaviour, IPointerClickHandler
    {
        public event Action OnClicked;

        public void OnPointerClick(PointerEventData eventData)
        {
            OnClicked?.Invoke();
        }
    }
}
