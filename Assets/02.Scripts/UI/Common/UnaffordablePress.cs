using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    // 골드가 모자라 꺼진 구매 버튼을 눌렀는지 알린다. 꺼진 버튼은 onClick이 오지 않는다.
    // 구매는 손을 뗄 때 일어나므로, 누르는 순간에 판단해야 방금 산 뒤 골드가 모자라진 것을 실패로 오해하지 않는다.
    public sealed class UnaffordablePress : MonoBehaviour, IPointerDownHandler
    {
        public event Action OnUnaffordablePressed;

        public bool IsUnaffordable { get; set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsUnaffordable && eventData.button == PointerEventData.InputButton.Left)
            {
                OnUnaffordablePressed?.Invoke();
            }
        }
    }
}
