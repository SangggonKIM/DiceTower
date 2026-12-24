using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼 전체의 출렁임(ButtonMotionView) 위에 겹치는 버튼별 연출의 베이스. 마우스가 닿고 떠난 때와 누른 때를 알려 준다.
    public abstract class ButtonReactionView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _button;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button.IsInteractable())
            {
                PlayRaise();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            PlayLower();
        }

        protected abstract void PlayRaise();

        protected abstract void PlayLower();

        protected abstract void PlayPress();

        protected abstract void ReturnToRest();

        private void OnEnable()
        {
            _button.onClick.AddListener(PlayPress);
            ReturnToRest();
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(PlayPress);
            ReturnToRest();
        }
    }
}
