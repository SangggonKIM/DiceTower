using System;
using UnityEngine;

namespace Game.Effects
{
    [Serializable]
    public sealed class BgmDuckSettings
    {
        [SerializeField, Range(0f, 24f)] private float _reductionDecibels = 6f;
        [SerializeField, Min(0f)] private float _holdSeconds = 0.2f;
        [SerializeField, Min(0f)] private float _recoverSeconds = 0.15f;

        public float ReductionDecibels
        {
            get { return _reductionDecibels; }
        }

        public float HoldSeconds
        {
            get { return _holdSeconds; }
        }

        public float RecoverSeconds
        {
            get { return _recoverSeconds; }
        }
    }
}
