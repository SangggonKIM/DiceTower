using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 그림자와 윗면이 따로 있는 큰 버튼(LOGIN). 움직임은 다른 버튼과 같고, 떠오르고 눌리는 만큼 그림자 거리도 바뀐다.
    // 마우스를 받는 영역은 그대로 두고 그림(_body)만 움직여야, 가장자리에서 닿았다 떨어졌다 하며 떨지 않는다.
    public sealed class JuicyButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler
    {
        [SerializeField] private Button _button;
        [SerializeField] private RectTransform _body;
        [SerializeField] private Shadow _shadow;
        [SerializeField] private ButtonPoseFeel _feel = new ButtonPoseFeel();

        [Header("그림자 거리(기준 해상도 px)")]
        [SerializeField] private Vector2 _restShadow = new Vector2(6f, -9f);
        [SerializeField] private Vector2 _raisedShadow = new Vector2(9f, -15f);
        [SerializeField] private Vector2 _pressedShadow = new Vector2(3f, -3f);

        private RectTransform _hitArea;
        private Vector2 _bodyRestPosition;
        private bool _isPointerInside;
        private float _pointerSide;
        private ButtonPoseMotion _motion;

        private void Awake()
        {
            _hitArea = (RectTransform)transform;
            _bodyRestPosition = _body.anchoredPosition;
            _motion = new ButtonPoseMotion(_feel);
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(_motion.PressAndRelease);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(_motion.PressAndRelease);
            _isPointerInside = false;
            _motion.Stop();
            DrawBody();
        }

        // 요청 중이라 비활성이 되거나 다시 눌 수 있게 되는 순간에도 따라가도록, 이벤트가 아니라 지금 상태를 본다.
        private void LateUpdate()
        {
            _motion.SetRaised(_isPointerInside && _button.IsInteractable());
            _motion.LeanTowards(_pointerSide);
            DrawBody();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isPointerInside = true;
            FollowPointer(eventData);
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            FollowPointer(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPointerInside = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button.IsInteractable())
            {
                _motion.PressDown();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _motion.Release();
        }

        // Tab으로 옮겨 왔을 때도 여기에 있다고 알려 준다.
        public void OnSelect(BaseEventData eventData)
        {
            if (!_isPointerInside)
            {
                _motion.Wobble();
            }
        }

        private void FollowPointer(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_hitArea, eventData.position, eventData.enterEventCamera, out Vector2 localPoint))
            {
                _pointerSide = Mathf.Clamp((localPoint.x - _hitArea.rect.center.x) / (_hitArea.rect.width * 0.5f), -1f, 1f);
            }
        }

        private void DrawBody()
        {
            _body.localScale = _motion.Scale;
            _body.localRotation = Quaternion.Euler(0f, 0f, _motion.Degrees);
            _body.anchoredPosition = _bodyRestPosition + _motion.Offset;
            Vector2 liftedShadow = Vector2.LerpUnclamped(_restShadow, _raisedShadow, _motion.Raise);
            _shadow.effectDistance = PixelGrid.Snap(Vector2.Lerp(liftedShadow, _pressedShadow, _motion.Press));
        }
    }
}
