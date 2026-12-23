using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    // 슬라이더에서 손을 뗀 순간을 알린다(저장, 미리 듣기).
    public sealed class SliderReleaseNotifier : MonoBehaviour, IPointerUpHandler
    {
        public event Action OnReleased;

        public void OnPointerUp(PointerEventData eventData)
        {
            OnReleased?.Invoke();
        }
    }
}
