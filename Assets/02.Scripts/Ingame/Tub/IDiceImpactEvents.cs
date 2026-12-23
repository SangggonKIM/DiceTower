using System;

namespace Game.Ingame
{
    public interface IDiceImpactEvents
    {
        // 주사위가 바닥·벽·다른 주사위에 부딪힌 세기(0~1). 물리 스텝마다 가장 센 것 하나만 알린다.
        event Action<float> OnDiceImpact;
    }
}
