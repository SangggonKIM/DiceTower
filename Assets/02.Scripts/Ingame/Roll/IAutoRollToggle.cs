using System;

namespace Game.Ingame
{
    public interface IAutoRollToggle
    {
        bool IsUnlocked { get; }

        bool IsEnabled { get; }

        float IntervalSeconds { get; }

        // 해금·켜짐·간격 중 하나라도 바뀌면 알린다.
        event Action OnAutoRollChanged;

        void ToggleEnabled();
    }
}
