using System;
using UnityEngine;

namespace Game.Ingame
{
    [Serializable]
    public sealed class DiceRetossSettings
    {
        [Tooltip("나온 눈을 보여 주고 다시 튀어 오르기까지의 시간(초).")]
        [SerializeField, Min(0f)] private float _holdSeconds = 0.22f;
        [SerializeField] private float _upSpeedMin = 6.8f;
        [SerializeField] private float _upSpeedMax = 8.8f;
        [SerializeField] private float _sideSpeed = 1.2f;
        [SerializeField] private float _spinDegrees = 1080f;

        public float HoldSeconds
        {
            get { return _holdSeconds; }
        }

        public float UpSpeedMin
        {
            get { return _upSpeedMin; }
        }

        public float UpSpeedMax
        {
            get { return _upSpeedMax; }
        }

        public float SideSpeed
        {
            get { return _sideSpeed; }
        }

        public float SpinDegrees
        {
            get { return _spinDegrees; }
        }
    }
}
