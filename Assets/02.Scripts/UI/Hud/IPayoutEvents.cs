using System;

namespace Game.UI
{
    public interface IPayoutEvents
    {
        // 이번 굴림 골드(gold)가 durationSeconds 동안 총 재화로 옮겨 가기 시작했다.
        event Action<double, float> OnPayoutStarted;
    }
}
