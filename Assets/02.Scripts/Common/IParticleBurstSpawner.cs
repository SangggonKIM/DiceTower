using UnityEngine;

namespace Game.Common
{
    public interface IParticleBurstSpawner
    {
        // maxSpeed: 월드 유닛/초. 입자마다 0.25~1배 사이로 흩어진다.
        void Burst(Vector2 worldPosition, Color color, int count, float maxSpeed);
    }
}
