using System;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

namespace Game.Ingame
{
    public sealed class DiceImpactSensor : IDiceImpactEvents
    {
        private readonly float _weakImpactSpeed;
        private readonly float _strongImpactSpeed;

        public DiceImpactSensor(DiceTubSettings settings)
        {
            _weakImpactSpeed = settings.WeakImpactSpeed;
            _strongImpactSpeed = settings.StrongImpactSpeed;
        }

        public event Action<float> OnDiceImpact;

        // 충돌 목록은 다음에 월드를 건드리면 무효가 되므로 Simulate 직후에 부르고 값만 꺼낸다.
        public void SenseImpacts(PhysicsWorld world)
        {
            float strongestSpeed = 0f;
            foreach (PhysicsEvents.ContactHitEvent hit in world.contactHitEvents)
            {
                strongestSpeed = Mathf.Max(strongestSpeed, hit.approachSpeed);
            }

            if (strongestSpeed >= _weakImpactSpeed)
            {
                OnDiceImpact?.Invoke(Mathf.InverseLerp(_weakImpactSpeed, _strongImpactSpeed, strongestSpeed));
            }
        }
    }
}
