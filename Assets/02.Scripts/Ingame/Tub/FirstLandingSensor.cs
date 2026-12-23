using System.Collections.Generic;
using UnityEngine.LowLevelPhysics2D;

namespace Game.Ingame
{
    // 통 안으로 던져진 주사위 가운데 하나가 처음으로 무언가에 닿는 순간을 찾는다.
    // 떨어지는 동안에는 위쪽 속도가 줄기만 하므로, 늘어났으면 부딪힌 것이다.
    public sealed class FirstLandingSensor
    {
        private const float MinSpeedGain = 0.5f;

        private readonly List<int> _fallingDice = new List<int>();
        private readonly List<float> _upSpeeds = new List<float>();

        public void Watch(int dieIndex, PhysicsBody body)
        {
            _fallingDice.Add(dieIndex);
            _upSpeeds.Add(body.linearVelocity.y);
        }

        public bool SenseLanding(IReadOnlyList<PhysicsBody> bodies)
        {
            for (int order = 0; order < _fallingDice.Count; order++)
            {
                float upSpeed = bodies[_fallingDice[order]].linearVelocity.y;
                if (upSpeed > _upSpeeds[order] + MinSpeedGain)
                {
                    return true;
                }

                _upSpeeds[order] = upSpeed;
            }

            return false;
        }

        public void Clear()
        {
            _fallingDice.Clear();
            _upSpeeds.Clear();
        }
    }
}
