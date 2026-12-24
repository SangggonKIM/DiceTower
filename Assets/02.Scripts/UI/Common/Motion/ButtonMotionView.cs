using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼 하나를 마우스와 클릭에 맞춰 움직인다. ButtonMotionPresenter가 씬의 모든 버튼에 붙인다.
    public sealed class ButtonMotionView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Selectable _selectable;
        private ButtonFeelData _feelData;
        private RectTransform _body;
        private RectTransform _bodyParent;
        private ButtonPoseMotion _motion;
        private PoseOverlay _overlay;
        private Camera _eventCamera;
        private bool _isPointerInside;
        private bool _isHovered;
        private float _pointerSide;

        public void Construct(Selectable selectable, ButtonFeelData feelData)
        {
            _selectable = selectable;
            _feelData = feelData;
            _body = selectable.targetGraphic.rectTransform;
            _bodyParent = (RectTransform)_body.parent;
            _motion = new ButtonPoseMotion(feelData.MixFeelForSize(_body.rect.size));
            _overlay = new PoseOverlay(_body);
        }

        public void PlayPress()
        {
            if (isActiveAndEnabled)
            {
                _motion.PressAndRelease();
            }
        }

        public void PlayRefusal()
        {
            if (isActiveAndEnabled)
            {
                _motion.Refuse();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _eventCamera = eventData.enterEventCamera;
            // 만들어진 직후에는 레이아웃이 크기를 정하기 전일 수 있어서, 마우스가 닿을 때 크기를 다시 본다.
            _motion.ChangeFeel(_feelData.MixFeelForSize(_body.rect.size));
            _isPointerInside = true;
            _isHovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPointerInside = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_selectable.IsInteractable() && eventData.button == PointerEventData.InputButton.Left)
            {
                _motion.PressDown();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_motion.Press > 0f)
            {
                _motion.Release();
            }
        }

        private void OnDisable()
        {
            _isPointerInside = false;
            _isHovered = false;
            _motion.Stop();
            _overlay.Remove();
        }

        private void LateUpdate()
        {
            FollowPointer();
            _motion.SetRaised(_isHovered && _selectable.IsInteractable());
            _motion.LeanTowards(_pointerSide);
            if (_motion.IsResting)
            {
                _overlay.Remove();
                return;
            }

            _overlay.Draw(_motion.Scale, _motion.Degrees, _motion.Offset);
        }

        // 기울며 가장자리가 마우스에서 벗어났다 닿았다 하면 버튼이 떤다. 그래서 움직이기 전의 영역을 벗어나야 떠난 것으로 본다.
        private void FollowPointer()
        {
            if (!_isHovered || Pointer.current == null)
            {
                return;
            }

            Vector2 screenPosition = Pointer.current.position.ReadValue();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_bodyParent, screenPosition, _eventCamera, out Vector2 parentPoint);
            Rect restRect = _overlay.RestRect;
            _isHovered = _isPointerInside || restRect.Contains(parentPoint);
            _pointerSide = Mathf.Clamp((parentPoint.x - restRect.center.x) / (restRect.width * 0.5f), -1f, 1f);
        }
    }
}
