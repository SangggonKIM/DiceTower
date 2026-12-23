using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 8절: 주사위가 들어오는 동안 좌우 덮개가 통 안쪽으로 열리고 슈트 레일이 밝아진다.
    public sealed class ChuteLidView : ViewBase
    {
        [SerializeField] private Transform _leftLidPivot;
        [SerializeField] private Transform _rightLidPivot;
        [SerializeField] private Transform[] _chuteRails;
        [SerializeField] private float _openAngleDegrees = 71.6f;
        [SerializeField] private Color _activeRailColor = new Color(1f, 0.9f, 0f);

        private readonly List<SpriteRenderer> _railRenderers = new List<SpriteRenderer>();
        private readonly List<Color> _idleRailColors = new List<Color>();

        private IDiceTubEntrance _entrance;
        private float _lidSeconds;
        private float _railBrightness;

        public void Construct(IDiceTubEntrance entrance, float lidSeconds)
        {
            _entrance = entrance;
            _lidSeconds = lidSeconds;
            CollectRailRenderers();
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

        private void CollectRailRenderers()
        {
            foreach (Transform rail in _chuteRails)
            {
                foreach (SpriteRenderer railRenderer in rail.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    _railRenderers.Add(railRenderer);
                    _idleRailColors.Add(railRenderer.color);
                }
            }
        }

        private void RenderEntrance(bool isOpen)
        {
            float openAngle = isOpen ? _openAngleDegrees : 0f;
            // 열릴 때는 첫 프레임부터 크게 움직여야 덮개 소리의 타격과 맞는다.
            Ease ease = isOpen ? Ease.OutBack : Ease.InOutSine;
            RotateLid(_leftLidPivot, openAngle, ease);
            RotateLid(_rightLidPivot, -openAngle, ease);
            DOTween.Kill(this);
            DOTween.To(() => _railBrightness, ApplyRailBrightness, isOpen ? 1f : 0f, _lidSeconds).SetTarget(this);
        }

        private void RotateLid(Transform lidPivot, float angleDegrees, Ease ease)
        {
            lidPivot.DOKill();
            lidPivot.DOLocalRotate(new Vector3(0f, 0f, angleDegrees), _lidSeconds).SetEase(ease);
        }

        private void ApplyRailBrightness(float brightness)
        {
            _railBrightness = brightness;
            for (int railIndex = 0; railIndex < _railRenderers.Count; railIndex++)
            {
                Color idleColor = _idleRailColors[railIndex];
                Color activeColor = new Color(_activeRailColor.r, _activeRailColor.g, _activeRailColor.b, idleColor.a);
                _railRenderers[railIndex].color = Color.Lerp(idleColor, activeColor, brightness);
            }
        }

        private void OnDestroy()
        {
            DOTween.Kill(this);
        }
    }
}
