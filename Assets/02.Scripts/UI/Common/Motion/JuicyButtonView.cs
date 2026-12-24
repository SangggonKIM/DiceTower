using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 마우스가 닿으면 커지며 갸우뚱 출렁이고, 누르면 납작해졌다가 튕겨 나온다.
    // 마우스를 받는 영역은 그대로 두고 그림(_body)만 움직여야, 가장자리에서 닿았다 떨어졌다 하며 떨지 않는다.
    public sealed class JuicyButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler
    {
        [SerializeField] private Button _button;
        [SerializeField] private RectTransform _body;
        [SerializeField] private Shadow _shadow;

        [Header("마우스 올림")]
        [SerializeField] private float _raisedScale = 0.045f;
        [SerializeField] private float _raiseSeconds = 0.22f;
        [SerializeField] private float _wobbleSeconds = 0.45f;
        [SerializeField] private float _wobbleScale = 0.045f;
        [SerializeField] private float _wobbleDegrees = 2.4f;
        [SerializeField] private float _wobbleSwings = 2.5f;
        [Tooltip("마우스가 있는 쪽으로 기우는 각도.")]
        [SerializeField] private float _leanDegrees = 1.1f;
        [SerializeField] private float _leanSharpness = 14f;
        [SerializeField] private float _swayDegrees = 0.45f;
        [SerializeField] private float _swayHeight = 2f;
        [SerializeField] private float _swaySeconds = 1.7f;

        [Header("누름")]
        [SerializeField] private float _pressSeconds = 0.06f;
        [SerializeField] private float _releaseSeconds = 0.55f;
        [SerializeField] private float _pressWiden = 0.03f;
        [SerializeField] private float _pressFlatten = 0.1f;

        [Header("그림자 거리(기준 해상도 px)")]
        [SerializeField] private Vector2 _restShadow = new Vector2(6f, -9f);
        [SerializeField] private Vector2 _raisedShadow = new Vector2(9f, -15f);
        [SerializeField] private Vector2 _pressedShadow = new Vector2(3f, -3f);

        private RectTransform _hitArea;
        private Vector2 _bodyRestPosition;
        private bool _isPointerInside;
        private bool _isRaised;
        private float _pointerSide;
        private float _lean;
        private float _raise;
        private float _press;
        private float _wobble;
        private Tween _raising;
        private Tween _pressing;
        private Tween _wobbling;

        private void Awake()
        {
            _hitArea = (RectTransform)transform;
            _bodyRestPosition = _body.anchoredPosition;
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(PlayPress);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(PlayPress);
            _raising?.Kill();
            _pressing?.Kill();
            _wobbling?.Kill();
            _isPointerInside = false;
            _isRaised = false;
            _lean = 0f;
            _raise = 0f;
            _press = 0f;
            _wobble = 0f;
            DrawBody();
        }

        private void LateUpdate()
        {
            RaiseWhenHovered();
            float targetLean = _isRaised ? _pointerSide : 0f;
            _lean = Mathf.Lerp(_lean, targetLean, 1f - Mathf.Exp(-_leanSharpness * Time.unscaledDeltaTime));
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
                Press(1f, _pressSeconds, Ease.OutQuad);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        // Tab으로 옮겨 왔을 때도 여기에 있다고 알려 준다.
        public void OnSelect(BaseEventData eventData)
        {
            if (!_isPointerInside)
            {
                Wobble();
            }
        }

        // 요청 중이라 비활성이 되거나 다시 눌 수 있게 되는 순간에도 따라가도록, 이벤트가 아니라 지금 상태를 본다.
        private void RaiseWhenHovered()
        {
            bool shouldRaise = _isPointerInside && _button.IsInteractable();
            if (shouldRaise == _isRaised)
            {
                return;
            }

            _isRaised = shouldRaise;
            _raising?.Kill();
            _raising = ValueTween.Create(_raise, shouldRaise ? 1f : 0f, _raiseSeconds, raise => _raise = raise)
                .SetEase(shouldRaise ? Ease.OutBack : Ease.OutQuad)
                .SetUpdate(true);
            if (shouldRaise)
            {
                Wobble();
            }
        }

        // Enter로 누르면 눌렀다 떼는 과정이 없어서, 클릭된 순간 눌림부터 다시 보여 준다.
        private void PlayPress()
        {
            Press(1f, _pressSeconds, Ease.OutQuad).OnComplete(Release);
        }

        private void Release()
        {
            Press(0f, _releaseSeconds, Ease.OutElastic);
        }

        private Tween Press(float target, float seconds, Ease ease)
        {
            _pressing?.Kill();
            _pressing = ValueTween.Create(_press, target, seconds, press => _press = press).SetEase(ease).SetUpdate(true);
            return _pressing;
        }

        private void Wobble()
        {
            _wobbling?.Kill();
            _wobbling = ValueTween.Create(0f, 1f, _wobbleSeconds, progress => _wobble = Mathf.Sin(progress * _wobbleSwings * Mathf.PI * 2f) * (1f - progress) * (1f - progress))
                .SetUpdate(true);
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
            float sway = Time.unscaledTime / _swaySeconds * Mathf.PI * 2f;
            float scale = 1f + _raise * _raisedScale + _wobble * _wobbleScale;
            float degrees = _wobble * _wobbleDegrees - _lean * _leanDegrees + Mathf.Sin(sway) * _swayDegrees * _raise;
            _body.localScale = new Vector3(scale * (1f + _press * _pressWiden), scale * (1f - _press * _pressFlatten), 1f);
            _body.localRotation = Quaternion.Euler(0f, 0f, degrees);
            _body.anchoredPosition = _bodyRestPosition + Vector2.up * (Mathf.Cos(sway * 0.5f) * _swayHeight * _raise);
            Vector2 liftedShadow = Vector2.LerpUnclamped(_restShadow, _raisedShadow, _raise);
            _shadow.effectDistance = PixelGrid.Snap(Vector2.Lerp(liftedShadow, _pressedShadow, _press));
        }
    }
}
