using System;
using UnityEngine;

namespace Game.Common
{
    // 주사위 면을 왼쪽에서 오른쪽으로 훑고 지나가는 빛(월드 좌표). 입장하는 주사위는 날아가는 중이라 위치를 매번 묻는다.
    public interface ILightSweepSpawner
    {
        void ShowSweep(Func<Vector2> findCenter, float size);
    }
}
