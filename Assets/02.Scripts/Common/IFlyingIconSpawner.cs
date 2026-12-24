using System;
using UnityEngine;

namespace Game.Common
{
    // 위치는 HUD 캔버스 평면 위의 월드 좌표다(RectTransform.position과 같은 공간).
    public interface IFlyingIconSpawner
    {
        void FlyIcon(FlyingIconKind kind, Color color, Vector3 from, Vector3 to, float delaySeconds, float flightSeconds, Action onArrived);
    }
}
