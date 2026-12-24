using System;

namespace Game.Ingame
{
    public interface IAutoRollToggle
    {
        bool IsUnlocked { get; }

        bool IsEnabled { get; }

        float IntervalSeconds { get; }

        // 다음 자동 굴림까지 남은 시간. 굴리는 동안에는 줄지 않고 IntervalSeconds에 머문다.
        float RemainingSeconds { get; }

        bool IsCountingDown { get; }

        // 해금·켜짐·간격 중 하나라도 바뀌면 알린다.
        event Action OnAutoRollChanged;

        void ToggleEnabled();
    }
}
