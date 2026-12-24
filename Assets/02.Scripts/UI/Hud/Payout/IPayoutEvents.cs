using System;

namespace Game.UI
{
    public interface IPayoutEvents
    {
        // 정산이 시작됐다. 화살표 LED가 먼저 켜지고, 동전은 조금 뒤에 떠난다.
        event Action<Payout> OnPayoutStarted;

        // 동전 한 무리가 총 재화에 들어갔다. (지금까지 들어간 무리 수, 전체 무리 수)
        event Action<int, int> OnCoinWaveArrived;

        // 엔딩으로 이어지는 굴림은 동전 없이 바로 지급한다.
        event Action OnPayoutSkipped;
    }
}
