using System.Collections.Generic;

namespace Game.Ingame
{
    // 기획서 17절: 속도가 임계값 미만인 상태가 일정 시간 이어지면 정착으로 본다. 한 번 정착하면 다음 토스까지 유지한다.
    public sealed class DiceSettleTracker
    {
        private readonly float _settleSpeed;
        private readonly float _settleHoldSeconds;
        private readonly List<float> _slowSeconds = new List<float>();
        private readonly List<bool> _isSettled = new List<bool>();

        public DiceSettleTracker(float settleSpeed, float settleHoldSeconds)
        {
            _settleSpeed = settleSpeed;
            _settleHoldSeconds = settleHoldSeconds;
        }

        public int SettledCount { get; private set; }

        public bool IsSettled(int dieIndex)
        {
            return _isSettled[dieIndex];
        }

        public void ResetAll(int dieCount)
        {
            _slowSeconds.Clear();
            _isSettled.Clear();
            for (int dieIndex = 0; dieIndex < dieCount; dieIndex++)
            {
                _slowSeconds.Add(0f);
                _isSettled.Add(false);
            }

            SettledCount = 0;
        }

        public bool TrackDie(int dieIndex, float speed, bool isAwake, float deltaTime)
        {
            if (_isSettled[dieIndex])
            {
                return false;
            }

            bool isSlow = !isAwake || speed < _settleSpeed;
            _slowSeconds[dieIndex] = isSlow ? _slowSeconds[dieIndex] + deltaTime : 0f;
            if (isAwake && _slowSeconds[dieIndex] < _settleHoldSeconds)
            {
                return false;
            }

            MarkSettled(dieIndex);
            return true;
        }

        public bool ForceSettle(int dieIndex)
        {
            if (_isSettled[dieIndex])
            {
                return false;
            }

            MarkSettled(dieIndex);
            return true;
        }

        public void Unsettle(int dieIndex)
        {
            if (!_isSettled[dieIndex])
            {
                return;
            }

            _isSettled[dieIndex] = false;
            _slowSeconds[dieIndex] = 0f;
            SettledCount--;
        }

        private void MarkSettled(int dieIndex)
        {
            _isSettled[dieIndex] = true;
            SettledCount++;
        }
    }
}
