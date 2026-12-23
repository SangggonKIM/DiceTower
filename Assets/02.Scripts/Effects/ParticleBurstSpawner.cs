using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 파티클은 ParticleSystem 하나에 Emit으로 쏘아서 입자마다 오브젝트를 만들지 않는다.
    // 프로토타입 burst: 방향은 무작위, 속도 0.25~1배, 살짝 위로 띄우고, 30%는 조금 큰 입자.
    public sealed class ParticleBurstSpawner : MonoBehaviour, IParticleBurstSpawner
    {
        private const float MinSpeedRatio = 0.25f;
        private const float UpwardSpeed = 0.72f;
        private const float SmallSize = 0.048f;
        private const float LargeSize = 0.072f;
        private const float LargeSizeChance = 0.3f;
        private const float MinLifetimeSeconds = 0.4f;
        private const float MaxLifetimeSeconds = 0.9f;

        [SerializeField] private ParticleSystem _particleSystem;

        public void Burst(Vector2 worldPosition, Color color, int count, float maxSpeed)
        {
            var emitParams = new ParticleSystem.EmitParams
            {
                position = worldPosition,
                applyShapeToPosition = false,
                startColor = color,
            };
            for (int particleIndex = 0; particleIndex < count; particleIndex++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(MinSpeedRatio, 1f) * maxSpeed;
                emitParams.velocity = new Vector3(Mathf.Cos(angle) * speed, (Mathf.Sin(angle) * speed) + UpwardSpeed, 0f);
                emitParams.startSize = Random.value < LargeSizeChance ? LargeSize : SmallSize;
                emitParams.startLifetime = Random.Range(MinLifetimeSeconds, MaxLifetimeSeconds);
                _particleSystem.Emit(emitParams, 1);
            }
        }
    }
}
