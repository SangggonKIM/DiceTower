using System;
using DG.Tweening;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 술잔에 뜬 증강 하나. 술이 있으면 수면을 따라 흔들리고, 술이 빠지면 바닥에 떨어져 튄다. 위치는 술잔 그림의 픽셀 단위다.
    public sealed class AugmentIceView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float LongestStepSeconds = 1f / 30f;
        private const float LongestBobPhase = 6f;
        private const int FirstShownStackCount = 2;
        private const string StackPrefix = "+";

        [SerializeField] private Image _iconImage;
        [SerializeField] private LivingIconView _livingIcon;
        [SerializeField] private TMP_Text _stackText;
        [Tooltip("아이콘 중심에서 개수 글자까지의 거리.")]
        [SerializeField] private Vector2 _stackOffset = new Vector2(8f, -5f);

        [Header("떠 있기")]
        [Tooltip("앞쪽 수면 테두리에서 아이콘 중심까지의 높이. 작을수록 깊이 잠긴다.")]
        [SerializeField] private float _centerAboveWaterline = 4f;
        [SerializeField] private float _centerAboveFloor = 8f;
        [SerializeField, Min(0f)] private float _buoyancy = 90f;
        [SerializeField, Min(0f)] private float _drag = 7f;
        [SerializeField, Range(0f, 1f)] private float _floorBounce = 0.45f;
        [SerializeField, Min(0f)] private float _bobDegrees = 4f;
        [SerializeField, Min(0f)] private float _landingTurnDegrees = 11f;
        [SerializeField, Min(0f)] private float _turnFollowSpeed = 9f;

        [Header("바닥에 닿음을 알리기")]
        [Tooltip("수면이 바닥 자리보다 이만큼 높아져야 다시 뜬 것으로 본다. 바닥에서 튀거나 떨리는 동안 또 알리지 않게 한다.")]
        [SerializeField, Min(0f)] private float _refloatClearance = 3f;
        [Tooltip("이보다 느리게(초당 픽셀) 닿으면 떨림으로 보고 알리지 않는다.")]
        [SerializeField, Min(0f)] private float _slowestFloorHit = 12f;

        [Header("떨어져 들어오기 · 쌓이기")]
        [SerializeField, Min(0f)] private float _dropHeight = 46f;
        [SerializeField, Min(0.05f)] private float _dropSeconds = 0.42f;
        [SerializeField, Min(0f)] private float _plungeSpeed = 95f;
        [SerializeField, Min(1f)] private float _stackPopScale = 1.7f;
        [SerializeField, Min(0.05f)] private float _stackPopSeconds = 0.7f;

        private Action<AugmentRow, bool> _hovered;
        private Action _hitFloor;
        private Tween _dropping;
        private Vector2 _spot;
        private float _bobPhase;
        private float _landingTurn;
        private float _height;
        private float _velocity;
        private float _turn;
        private float _dropOffset;
        private bool _isPlaced;

        public AugmentRow Augment { get; private set; }

        public bool IsOnFloor { get; private set; }

        // 개수 글자는 술과 유리에 가리지 않도록 맨 앞 층(stackParent)으로 옮긴다.
        public void Bind(AugmentRow augment, Sprite icon, Vector2 spot, RectTransform stackParent, Action<AugmentRow, bool> hovered, Action hitFloor)
        {
            _stackText.rectTransform.SetParent(stackParent, false);
            Augment = augment;
            _iconImage.sprite = icon;
            _livingIcon.Wake(icon);
            _spot = spot;
            _hovered = hovered;
            _hitFloor = hitFloor;
            _bobPhase = UnityEngine.Random.Range(0f, LongestBobPhase);
            _landingTurn = UnityEngine.Random.Range(-_landingTurnDegrees, _landingTurnDegrees);
        }

        public void RenderStack(int stackCount)
        {
            _stackText.text = stackCount >= FirstShownStackCount ? StackPrefix + stackCount : string.Empty;
        }

        public void PopStack()
        {
            _livingIcon.Flare();
            _stackText.transform.DOKill();
            ScalePulse.PlayBounce(_stackText.transform, 1f, _stackPopScale, _stackPopSeconds).SetTarget(_stackText.transform).SetUpdate(true);
        }

        public void DropIn(Action landed)
        {
            _livingIcon.Flare();
            _dropping?.Kill();
            _dropOffset = _dropHeight;
            _dropping = ValueTween.Create(_dropHeight, 0f, _dropSeconds, offset => _dropOffset = offset)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    _velocity = -_plungeSpeed;
                    landed();
                });
        }

        public void Float(ILiquorSurface surface, float deltaSeconds)
        {
            float step = Mathf.Min(deltaSeconds, LongestStepSeconds);
            LiquorPose pose = surface.Pose;
            float waterline = surface.Shape.FrontWaterlineAt(_spot.x, pose.SurfaceAt(_spot.x));
            float floating = waterline + _centerAboveWaterline + _spot.y;
            float resting = surface.Shape.FloorAt(_spot.x) + _centerAboveFloor + _spot.y;
            bool isAground = floating <= resting;
            if (!_isPlaced)
            {
                IsOnFloor = isAground;
            }
            else if (floating > resting + _refloatClearance)
            {
                IsOnFloor = false;
            }

            MoveToward(Mathf.Max(floating, resting), resting, step);

            float bob = Mathf.Sin(pose.Phase + _bobPhase) * _bobDegrees;
            float turn = isAground ? _landingTurn : pose.SlopeDegreesAt(_spot.x) + bob;
            _turn = Mathf.Lerp(_turn, turn, 1f - Mathf.Exp(-_turnFollowSpeed * step));

            var iceTransform = (RectTransform)transform;
            iceTransform.anchoredPosition = new Vector2(surface.Shape.CenterX + _spot.x, _height + _dropOffset);
            iceTransform.localRotation = Quaternion.Euler(0f, 0f, _turn);
            _stackText.rectTransform.anchoredPosition = iceTransform.anchoredPosition + _stackOffset;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _livingIcon.Flare();
            _hovered(Augment, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered(Augment, false);
        }

        private void MoveToward(float target, float resting, float step)
        {
            if (!_isPlaced)
            {
                _isPlaced = true;
                _height = target;
                return;
            }

            _velocity += (((target - _height) * _buoyancy) - (_velocity * _drag)) * step;
            _height += _velocity * step;
            if (_height < resting)
            {
                TouchFloor(target <= resting, -_velocity);
                _height = resting;
                _velocity = Mathf.Abs(_velocity) * _floorBounce;
            }
        }

        // 술에 뜬 채 깊이 잠겼다가 바닥을 스치는 것은 닿은 것으로 치지 않는다. 떨어져 들어오는 중이면 DropIn이 끝날 때 닿는다.
        private void TouchFloor(bool isAground, float hitSpeed)
        {
            if (IsOnFloor || !isAground)
            {
                return;
            }

            IsOnFloor = true;
            if (_dropOffset <= 0f && hitSpeed >= _slowestFloorHit)
            {
                _hitFloor();
            }
        }

        private void OnDisable()
        {
            _dropping?.Kill();
            _dropOffset = 0f;
            _stackText.transform.DOKill();
            _stackText.transform.localScale = Vector3.one;
        }
    }
}
