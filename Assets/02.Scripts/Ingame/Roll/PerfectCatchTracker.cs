using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    // 기획서 5-2: 눈이 공개된 주사위마다 WindowSeconds 동안 판정 창이 열린다. 창 안에서 잡으면 PERFECT.
    // 연속 성공 수는 굴림마다 0에서 시작하고 EARLY/LATE가 나오면 끊긴다.
    public sealed class PerfectCatchTracker : IPerfectCatchInput, IPerfectCatchEvents, IPerfectCatchWindows
    {
        private const float NotRevealed = float.NegativeInfinity;

        private readonly RollService _rollService;
        private readonly float _windowSeconds;
        private readonly List<float> _windowCloseTimes = new List<float>();
        private readonly List<bool> _isCaughtByDie = new List<bool>();

        private float _clockSeconds;
        private float _latestCloseTime;
        private bool _isRollActive;
        private int _streak;

        public PerfectCatchTracker(RollService rollService, PerfectSettings perfect)
        {
            _rollService = rollService;
            _windowSeconds = (float)perfect.WindowSeconds;
        }

        public event Action<int, float> OnWindowOpened;

        public event Action<int, int> OnDieCaught;

        public event Action<int, PerfectCatchResult> OnCatchMissed;

        public event Action OnCatchesReset;

        public bool HasOpenWindow
        {
            get { return _isRollActive && _clockSeconds < _latestCloseTime; }
        }

        public void BeginRoll(int dieCount)
        {
            _isRollActive = true;
            _streak = 0;
            _latestCloseTime = _clockSeconds;
            _windowCloseTimes.Clear();
            _isCaughtByDie.Clear();
            for (int dieIndex = 0; dieIndex < dieCount; dieIndex++)
            {
                _windowCloseTimes.Add(NotRevealed);
                _isCaughtByDie.Add(false);
            }

            OnCatchesReset?.Invoke();
        }

        public void OpenWindow(int dieIndex)
        {
            float closeTime = _clockSeconds + _windowSeconds;
            _windowCloseTimes[dieIndex] = closeTime;
            _latestCloseTime = Math.Max(_latestCloseTime, closeTime);
            OnWindowOpened?.Invoke(dieIndex, _windowSeconds);
        }

        public void Advance(float deltaTime)
        {
            _clockSeconds += deltaTime;
        }

        public void EndRoll()
        {
            _isRollActive = false;
        }

        public PerfectCatchResult TryCatchDie(int dieIndex, bool isSweep)
        {
            if (!_isRollActive || dieIndex < 0 || dieIndex >= _windowCloseTimes.Count || _isCaughtByDie[dieIndex])
            {
                return PerfectCatchResult.Ignored;
            }

            float closeTime = _windowCloseTimes[dieIndex];
            bool isRevealed = !float.IsNegativeInfinity(closeTime);
            if (isRevealed && _clockSeconds < closeTime)
            {
                CatchDie(dieIndex);
                return PerfectCatchResult.Perfect;
            }

            if (isSweep)
            {
                return PerfectCatchResult.Ignored;
            }

            PerfectCatchResult miss = isRevealed ? PerfectCatchResult.Late : PerfectCatchResult.Early;
            _streak = 0;
            OnCatchMissed?.Invoke(dieIndex, miss);
            return miss;
        }

        private void CatchDie(int dieIndex)
        {
            _isCaughtByDie[dieIndex] = true;
            _streak++;
            _rollService.MarkPerfectDie(dieIndex);
            OnDieCaught?.Invoke(dieIndex, _streak);
        }
    }
}
