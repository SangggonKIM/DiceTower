using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 제자리에 놓인 카드의 자세. 평소에는 천천히 흔들리고, 마우스를 올리면 커지며 마우스 쪽으로 기울고, 고르면 떠올라 테두리가 빛난다.
    // 마우스는 움직이지 않는 카드 자리(HoverArea)가 받아서, 카드가 커지거나 기울어도 올림이 깜빡이지 않는다.
    [RequireComponent(typeof(HoverArea))]
    public sealed class CardPoseMotion : MonoBehaviour, IPointerMoveHandler, IPointerEnterHandler
    {
        private const float FullTurn = 2f * Mathf.PI;
        private const float BobTurnRatio = 0.5f;

        [SerializeField] private AugmentCardFeelData _feel;
        [SerializeField] private HoverArea _hoverArea;
        [Tooltip("그림자와 카드 그림을 함께 담은 부모.")]
        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _face;
        [SerializeField] private CardTiltMesh _faceTilt;
        [SerializeField] private CardFaceLight _light;
        [SerializeField] private Image _shadow;
        [SerializeField] private CardTiltMesh _shadowTilt;

        private Vector2 _pointerFromCenter;
        private Vector2 _tiltDegrees;
        private float _hoverAmount;
        private float _selectAmount;
        private float _dimAmount;
        private float _swayAmount;

        // false면 마우스에 반응하지 않고 흔들림도 멈춘다. 나눠 주거나 사라지는 동안에 쓴다.
        public bool IsResponsive { get; set; }

        public bool IsSelected { get; set; }

        public bool IsDimmed { get; set; }

        // 뒤집을 때 세로축으로 돌아간 각도.
        public float TurnDegrees { get; set; }

        // 카드마다 다르게 흔들리게 하는 시작 시점(0~1).
        public float SwayPhase { get; set; }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ReadPointer(eventData);
            if (IsResponsive)
            {
                _light.SweepShine(_feel.ShineSeconds);
            }
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            ReadPointer(eventData);
        }

        public void ResetPose()
        {
            IsResponsive = false;
            IsSelected = false;
            IsDimmed = false;
            TurnDegrees = 0f;
            _tiltDegrees = Vector2.zero;
            _hoverAmount = 0f;
            _selectAmount = 0f;
            _dimAmount = 0f;
            _swayAmount = 0f;
            _light.TurnOff();
            ApplyPose();
        }

        private void Update()
        {
            bool isHovered = IsResponsive && _hoverArea.IsHovered;
            float hoverFollow = FollowRatio(_feel.FollowSeconds);
            float selectFollow = FollowRatio(_feel.SelectFollowSeconds);
            _hoverAmount = Mathf.Lerp(_hoverAmount, isHovered ? 1f : 0f, hoverFollow);
            _tiltDegrees = Vector2.Lerp(_tiltDegrees, isHovered ? _pointerFromCenter * _feel.MaxTiltDegrees : Vector2.zero, hoverFollow);
            _selectAmount = Mathf.Lerp(_selectAmount, IsSelected ? 1f : 0f, selectFollow);
            _dimAmount = Mathf.Lerp(_dimAmount, IsDimmed ? 1f : 0f, selectFollow);
            _swayAmount = Mathf.Lerp(_swayAmount, IsResponsive ? 1f : 0f, selectFollow);
            ApplyPose();
        }

        private static float FollowRatio(float seconds)
        {
            return 1f - Mathf.Exp(-Time.unscaledDeltaTime / seconds);
        }

        private void ApplyPose()
        {
            float raised = Mathf.Max(_hoverAmount, _selectAmount);
            float scale = Mathf.Lerp(1f, _feel.HoverScale, raised);
            float swayTurn = ((Time.unscaledTime / _feel.SwaySeconds) + SwayPhase) * FullTurn;
            float bob = Mathf.Sin(swayTurn * BobTurnRatio) * _feel.SwayHeight * _swayAmount;
            _body.localScale = new Vector3(scale, scale, 1f);
            _body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(swayTurn) * _feel.SwayDegrees * _swayAmount);
            _body.anchoredPosition = new Vector2(0f, bob + (_feel.SelectLift * _selectAmount));

            Vector2 tilt = _tiltDegrees + new Vector2(TurnDegrees, 0f);
            _faceTilt.Tilt(tilt);
            _shadowTilt.Tilt(tilt);
            _light.SetRim(_selectAmount);
            _face.color = Color.Lerp(Color.white, _feel.DimColor, _dimAmount);

            _shadow.rectTransform.anchoredPosition = _feel.ShadowOffsetAt(raised);
            Color shadowColor = _shadow.color;
            shadowColor.a = _feel.ShadowOpacityAt(raised);
            _shadow.color = shadowColor;
        }

        private void ReadPointer(PointerEventData eventData)
        {
            RectTransform area = _hoverArea.Rect;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.enterEventCamera, out Vector2 point))
            {
                return;
            }

            Vector2 fromCenter = (point - area.rect.center) / (area.rect.size * 0.5f);
            _pointerFromCenter = new Vector2(Mathf.Clamp(fromCenter.x, -1f, 1f), Mathf.Clamp(fromCenter.y, -1f, 1f));
        }
    }
}
