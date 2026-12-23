using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Game.Ingame
{
    // 기획서 5-2: 착지한 주사위를 클릭하거나, 누른 채 더미 위를 훑어 PERFECT를 노린다.
    // UI 위에서 시작한 누름(버튼 클릭 등)은 주사위 판정에 쓰지 않는다.
    public sealed class PerfectClickInput : MonoBehaviour
    {
        // 작은 주사위도 잡히도록 판정 반지름을 보이는 크기보다 조금 넓힌다.
        private const float HitRadiusPerSize = 0.6f;
        private const int NoDie = -1;

        private IPerfectCatchInput _catchInput;
        private IDiceTubPoses _poses;
        private Camera _worldCamera;
        private bool _isPressStartedOverUi;

        public void Construct(IPerfectCatchInput catchInput, IDiceTubPoses poses, Camera worldCamera)
        {
            _catchInput = catchInput;
            _poses = poses;
            _worldCamera = worldCamera;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (_catchInput == null || mouse == null || !mouse.leftButton.isPressed)
            {
                return;
            }

            bool isPressStart = mouse.leftButton.wasPressedThisFrame;
            if (isPressStart)
            {
                _isPressStartedOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            }

            if (_isPressStartedOverUi)
            {
                return;
            }

            Vector2 worldPoint = _worldCamera.ScreenToWorldPoint(mouse.position.ReadValue());
            int dieIndex = FindDieAt(worldPoint);
            if (dieIndex != NoDie)
            {
                _catchInput.TryCatchDie(dieIndex, isSweep: !isPressStart);
            }
        }

        private int FindDieAt(Vector2 worldPoint)
        {
            int nearestDie = NoDie;
            float nearestDistanceSquared = float.MaxValue;
            for (int dieIndex = 0; dieIndex < _poses.DieCount; dieIndex++)
            {
                DiePose pose = _poses.GetDiePose(dieIndex);
                float hitRadius = pose.Size * HitRadiusPerSize;
                float distanceSquared = (pose.Position - worldPoint).sqrMagnitude;
                if (distanceSquared <= hitRadius * hitRadius && distanceSquared < nearestDistanceSquared)
                {
                    nearestDie = dieIndex;
                    nearestDistanceSquared = distanceSquared;
                }
            }

            return nearestDie;
        }
    }
}
