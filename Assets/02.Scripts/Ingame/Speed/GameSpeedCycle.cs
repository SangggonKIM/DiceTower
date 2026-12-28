using System;
using System.Collections.Generic;
using Game.Common;

namespace Game.Ingame
{
    // 기획서 12절 SPEED: BalanceTable.SpeedOptions를 차례로 돈다. 저장하지 않고 x1로 시작한다.
    public sealed class GameSpeedCycle
    {
        private readonly IReadOnlyList<double> _speedOptions;
        private readonly IGameSpeed _gameSpeed;
        private int _speedIndex;

        public GameSpeedCycle(IReadOnlyList<double> speedOptions, IGameSpeed gameSpeed)
        {
            _speedOptions = speedOptions;
            _gameSpeed = gameSpeed;
            _gameSpeed.SetGameTimeScale((float)CurrentSpeed);
        }

        public event Action OnSpeedChanged;

        public double CurrentSpeed
        {
            get { return _speedOptions[_speedIndex]; }
        }

        public int SpeedIndex
        {
            get { return _speedIndex; }
        }

        public int SpeedCount
        {
            get { return _speedOptions.Count; }
        }

        public void SelectNextSpeed()
        {
            _speedIndex = (_speedIndex + 1) % _speedOptions.Count;
            _gameSpeed.SetGameTimeScale((float)CurrentSpeed);
            OnSpeedChanged?.Invoke();
        }
    }
}
