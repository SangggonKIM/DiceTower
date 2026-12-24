using System;

namespace Game.UI
{
    // 점수판 가운데 숫자(다음 마일스톤까지 남은 주사위)가 0까지 넘어간 순간. 인자는 그때의 보유 주사위 수.
    public interface IMilestoneCountdown
    {
        event Action<int> OnCountedDown;
    }
}
