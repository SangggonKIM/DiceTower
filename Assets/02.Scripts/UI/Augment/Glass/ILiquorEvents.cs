using System;

namespace Game.UI
{
    // 술잔의 술이 실제로 움직이는 순간들.
    public interface ILiquorEvents
    {
        // 차오르기 시작한 순간. 잔 높이를 1로 본 상승 폭이고, 저장된 높이를 되살리는 만큼은 뺀다.
        event Action<float> OnRiseStarted;

        event Action OnRiseEnded;

        event Action OnBrimmed;

        event Action OnDrainStarted;

        // 연출 도중 화면이 닫혔다.
        event Action OnInterrupted;
    }
}
