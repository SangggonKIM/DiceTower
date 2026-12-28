using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 커서 모양 하나의 나타남과 눌림. 가리키는 지점(피벗)을 축으로 움직여 눌러도 가리키는 곳이 어긋나지 않는다.
    public sealed class CursorSkinView : MonoBehaviour
    {
        private const float PoseSteps = 8f;

        [SerializeField] private RectTransform _body;
        [SerializeField] private Shadow _shadow;

        [Header("나타남")]
        [SerializeField] private float _appearSeconds = 0.22f;
        [SerializeField] private float _appearScale = 0.5f;
        [SerializeField] private float _appearDegrees = 30f;

        [Header("눌림")]
        [SerializeField] private float _pressSeconds = 0.05f;
        [SerializeField] private float _releaseSeconds = 0.4f;
        [SerializeField] private float _pressedScale = 0.82f;
        [SerializeField] private float _pressedDegrees = 8f;

        [Header("그림자 거리(기준 해상도 px)")]
        [SerializeField] private Vector2 _restShadow = new Vector2(6f, -9f);
        [SerializeField] private Vector2 _pressedShadow = new Vector2(3f, -3f);

        private float _appear = 1f;
        private float _press;
        private Tween _appearing;
        private Tween _pressing;

        public event Action OnPressed;

        public event Action OnReleased;

        // 구워 둔 그림을 다시 쓸 수 있게 움직임을 몇 단계로 끊은 자세.
        public CursorPose SteppedPose
        {
            get { return CalculatePose(Mathf.Round(_appear * PoseSteps) / PoseSteps, Mathf.Round(_press * PoseSteps) / PoseSteps); }
        }

        public void Show(bool isPressed)
        {
            gameObject.SetActive(true);
            _press = 0f;
            _appearing = ValueTween.Create(0f, 1f, _appearSeconds, SetAppear).SetEase(Ease.OutBack).SetUpdate(true);
            SetAppear(0f);
            if (isPressed)
            {
                Press();
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void Press()
        {
            TweenPress(1f, _pressSeconds, Ease.OutQuad);
            OnPressed?.Invoke();
        }

        public void Release()
        {
            TweenPress(0f, _releaseSeconds, Ease.OutElastic);
            OnReleased?.Invoke();
        }

        private void OnDisable()
        {
            _appearing?.Kill();
            _pressing?.Kill();
        }

        private void TweenPress(float target, float seconds, Ease ease)
        {
            _pressing?.Kill();
            _pressing = ValueTween.Create(_press, target, seconds, SetPress).SetEase(ease).SetUpdate(true);
        }

        private void SetAppear(float appear)
        {
            _appear = appear;
            DrawBody();
        }

        private void SetPress(float press)
        {
            _press = press;
            DrawBody();
        }

        private void DrawBody()
        {
            CursorPose pose = CalculatePose(_appear, _press);
            _body.localScale = new Vector3(pose.Scale, pose.Scale, 1f);
            _body.localRotation = Quaternion.Euler(0f, 0f, pose.Degrees);
            _shadow.effectDistance = pose.ShadowDistance;
        }

        private CursorPose CalculatePose(float appear, float press)
        {
            float scale = Mathf.LerpUnclamped(_appearScale, 1f, appear) * Mathf.LerpUnclamped(1f, _pressedScale, press);
            float degrees = ((1f - appear) * _appearDegrees) + (press * _pressedDegrees);
            return new CursorPose(scale, degrees, PixelGrid.Snap(Vector2.Lerp(_restShadow, _pressedShadow, press)));
        }
    }
}
