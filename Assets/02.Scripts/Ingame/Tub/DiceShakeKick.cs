using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Ingame
{
    // 흔드는 동안 주기마다 일부 주사위를 위로 튀긴다. 게이지(0~1.25)가 오를수록 더 많이, 더 세게 튄다(빠른 굴림은 게이지 0).
    [Serializable]
    public sealed class DiceShakeKick
    {
        [SerializeField] private float _intervalSeconds = 0.11f;
        [SerializeField] private float _chance = 0.6f;
        [SerializeField] private float _chancePerGauge;
        [SerializeField] private float _upSpeedMin = 1.2f;
        [SerializeField] private float _upSpeedMax = 3.12f;
        [SerializeField] private float _upSpeedMaxPerGauge;
        [SerializeField] private float _sideSpeed = 0.96f;
        [SerializeField] private float _sideSpeedPerGauge;
        [SerializeField] private float _spinDegrees = 286f;

        public float IntervalSeconds
        {
            get { return _intervalSeconds; }
        }

        public bool RollKickChance(float gauge)
        {
            return Random.value < _chance + (_chancePerGauge * Mathf.Min(1f, gauge));
        }

        public float RollUpSpeed(float gauge)
        {
            return Random.Range(_upSpeedMin, _upSpeedMax + (_upSpeedMaxPerGauge * gauge));
        }

        public float RollSideSpeedChange(float gauge)
        {
            float sideSpeed = _sideSpeed + (_sideSpeedPerGauge * gauge);
            return Random.Range(-sideSpeed, sideSpeed);
        }

        public float RollSpinChangeRadians()
        {
            return Random.Range(-_spinDegrees, _spinDegrees) * Mathf.Deg2Rad;
        }
    }
}
