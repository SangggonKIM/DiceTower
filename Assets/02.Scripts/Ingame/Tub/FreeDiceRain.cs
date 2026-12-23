using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 공짜 주사위가 두 묶음으로 쏟아지는 시각표. 소리 길이는 배속(SPEED)·히트스톱을 따르지 않으므로 실제 시간으로 잰다.
    // 첫 착지 순간은 물리가 정하므로, 그때를 소리의 타격으로 삼고 둘째 묶음을 첫 묶음이 떨어지는 데 걸린 시간만큼 먼저 출발시킨다.
    public sealed class FreeDiceRain
    {
        // 통이 가득 차 떨어질 틈이 없으면 착지를 못 느낄 수 있어서, 이만큼 지나면 닿은 것으로 본다.
        private const float LandingTimeoutSeconds = 1.6f;

        private readonly GenesisRainTimings _timings;
        private readonly float _firstHitSeconds;
        private float _clock;
        private float _secondWaveStartClock;
        private int _firstWaveCount;
        private int _secondWaveCount;
        private int _startedCount;

        public FreeDiceRain(GenesisRainTimings timings, float firstHitSeconds)
        {
            _timings = timings;
            _firstHitSeconds = firstHitSeconds;
        }

        public bool IsRaining { get; private set; }

        public bool HasLanded { get; private set; }

        public bool HasSecondWave
        {
            get { return _secondWaveCount > 0; }
        }

        public bool IsLandingOverdue
        {
            get { return _startedCount > 0 && !HasLanded && _clock >= LandingTimeoutSeconds; }
        }

        public void Begin(int diceCount)
        {
            _firstWaveCount = (diceCount + 1) / 2;
            _secondWaveCount = diceCount - _firstWaveCount;
            _startedCount = 0;
            _clock = 0f;
            HasLanded = false;
            IsRaining = diceCount > 0;
        }

        public void AdvanceClock(float realDeltaTime)
        {
            if (_startedCount > 0)
            {
                _clock += realDeltaTime;
            }
        }

        // 시각은 첫 주사위가 출발한 순간부터 센다.
        public bool IsNextDieDue()
        {
            if (_startedCount == 0)
            {
                return true;
            }

            if (_startedCount < _firstWaveCount)
            {
                return _clock >= _timings.FirstWaveSeconds * _startedCount / _firstWaveCount;
            }

            int secondWaveOrder = _startedCount - _firstWaveCount;
            return HasLanded && _clock >= _secondWaveStartClock + (_timings.SecondWaveSeconds * secondWaveOrder / _secondWaveCount);
        }

        public void MarkDieStarted()
        {
            _startedCount++;
            if (_startedCount >= _firstWaveCount + _secondWaveCount)
            {
                IsRaining = false;
            }
        }

        // fallSeconds: 첫 주사위가 출발해서 닿을 때까지 걸린 시간(지금 배속의 실제 시간).
        public void MarkLanded(float fallSeconds)
        {
            HasLanded = true;
            _secondWaveStartClock = _clock + _timings.SecondLandingSeconds - _firstHitSeconds - fallSeconds;
        }

        public void Cancel()
        {
            IsRaining = false;
            HasLanded = true;
        }
    }
}
