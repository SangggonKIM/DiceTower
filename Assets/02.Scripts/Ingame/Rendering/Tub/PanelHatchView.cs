using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 8절: 주사위가 들어오는 동안 두 골드 패널 밑의 양문 덮개가 아래로 열리고, 그 사이로 빛이 샌다.
    public sealed class PanelHatchView : ViewBase
    {
        [Tooltip("왼쪽 끝이 경첩인 덮개.")]
        [SerializeField] private Transform[] _leftDoors;
        [Tooltip("오른쪽 끝이 경첩인 덮개.")]
        [SerializeField] private Transform[] _rightDoors;
        [SerializeField] private SpriteRenderer[] _glows;
        [SerializeField] private float _openAngleDegrees = 52f;
        [SerializeField, Range(0f, 1f)] private float _glowAlpha = 0.4f;

        private IDiceTubEntrance _entrance;
        private float _hatchSeconds;

        public void Construct(IDiceTubEntrance entrance, float hatchSeconds)
        {
            _entrance = entrance;
            _hatchSeconds = hatchSeconds;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _entrance.OnEntranceOpenChanged += RenderEntrance;
        }

        protected override void Unsubscribe()
        {
            _entrance.OnEntranceOpenChanged -= RenderEntrance;
        }

        private void Awake()
        {
            foreach (SpriteRenderer glow in _glows)
            {
                Color color = glow.color;
                color.a = 0f;
                glow.color = color;
            }
        }

        private void RenderEntrance(bool isOpen)
        {
            float openAngle = isOpen ? _openAngleDegrees : 0f;
            // 열릴 때는 첫 프레임부터 크게 움직여야 덮개 소리의 타격과 맞는다.
            Ease ease = isOpen ? Ease.OutBack : Ease.InQuad;
            RotateDoors(_leftDoors, -openAngle, ease);
            RotateDoors(_rightDoors, openAngle, ease);
            foreach (SpriteRenderer glow in _glows)
            {
                glow.DOKill();
                glow.DOFade(isOpen ? _glowAlpha : 0f, _hatchSeconds);
            }
        }

        private void RotateDoors(Transform[] doors, float angleDegrees, Ease ease)
        {
            foreach (Transform door in doors)
            {
                door.DOKill();
                door.DOLocalRotate(new Vector3(0f, 0f, angleDegrees), _hatchSeconds).SetEase(ease);
            }
        }

        private void OnDestroy()
        {
            KillTweens();
        }

        private void KillTweens()
        {
            foreach (Transform door in _leftDoors)
            {
                door.DOKill();
            }

            foreach (Transform door in _rightDoors)
            {
                door.DOKill();
            }

            foreach (SpriteRenderer glow in _glows)
            {
                glow.DOKill();
            }
        }
    }
}
