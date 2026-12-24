using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 굴리는 동안만 통을 덮는 검은 뚜껑. 골드 패널 뒤 위쪽에서 떨어져 닫히고, 주사위가 다 멈추면 위로 사라진다.
    public sealed class TubLidView : ViewBase, ITubLidEvents
    {
        [SerializeField] private Transform _lid;
        [SerializeField] private SpriteRenderer _lidRenderer;
        [SerializeField] private float _hiddenHeight = 4.2f;
        [SerializeField] private SfxData _closeSfx;
        [SerializeField] private SfxData _openSfx;

        [Header("닫힘")]
        [SerializeField] private float _closeSeconds = 0.16f;

        [Header("열림")]
        [SerializeField] private float _pressDepth = 0.06f;
        [SerializeField] private float _pressSeconds = 0.07f;
        [SerializeField] private float _openSeconds = 0.3f;
        [SerializeField] private float _openTiltDegrees = 7f;

        private IRollFlowEvents _rollEvents;
        private ISfxPlayer _sfxPlayer;
        private Vector3 _closedPosition;
        private float _height;
        private bool _isCovering;
        private Sequence _moving;

        public event Action OnLidClosed;

        public void Construct(IRollFlowEvents rollEvents, ISfxPlayer sfxPlayer)
        {
            _rollEvents = rollEvents;
            _sfxPlayer = sfxPlayer;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnPhaseChanged += CoverWhileRolling;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnPhaseChanged -= CoverWhileRolling;
            _moving?.Kill();
            _isCovering = false;
            HideLid();
        }

        private void Awake()
        {
            _closedPosition = _lid.localPosition;
            HideLid();
        }

        private void CoverWhileRolling(RollPhase phase)
        {
            bool shouldCover = phase == RollPhase.Charging || phase == RollPhase.Shaking || phase == RollPhase.Settling;
            if (shouldCover == _isCovering)
            {
                return;
            }

            _isCovering = shouldCover;
            _moving?.Kill();
            _moving = shouldCover ? CreateCloseSequence() : CreateOpenSequence();
        }

        private Sequence CreateCloseSequence()
        {
            _lidRenderer.enabled = true;
            _lid.localRotation = Quaternion.identity;
            return DOTween.Sequence()
                .Append(DOTween.To(() => _height, PlaceLid, 0f, _closeSeconds).SetEase(Ease.InQuad))
                .InsertSfx(_closeSeconds, _sfxPlayer, _closeSfx)
                .AppendCallback(() => OnLidClosed?.Invoke());
        }

        private Sequence CreateOpenSequence()
        {
            float tilt = UnityEngine.Random.value < 0.5f ? -_openTiltDegrees : _openTiltDegrees;
            return DOTween.Sequence()
                .Append(DOTween.To(() => _height, PlaceLid, -_pressDepth, _pressSeconds).SetEase(Ease.OutQuad))
                .InsertSfx(_pressSeconds, _sfxPlayer, _openSfx)
                .Append(DOTween.To(() => _height, PlaceLid, _hiddenHeight, _openSeconds).SetEase(Ease.InQuad))
                .Join(_lid.DOLocalRotate(new Vector3(0f, 0f, tilt), _openSeconds).SetEase(Ease.OutQuad))
                .AppendCallback(HideLid);
        }

        private void HideLid()
        {
            PlaceLid(_hiddenHeight);
            _lidRenderer.enabled = false;
        }

        private void PlaceLid(float height)
        {
            _height = height;
            _lid.localPosition = _closedPosition + (Vector3.up * height);
        }
    }
}
