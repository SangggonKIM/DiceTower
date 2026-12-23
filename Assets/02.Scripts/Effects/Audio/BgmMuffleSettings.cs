using System;
using UnityEngine;

namespace Game.Effects
{
    [Serializable]
    public sealed class BgmMuffleSettings
    {
        [SerializeField, Range(100f, 5000f)] private float _cutoffHz = 600f;
        [SerializeField, Range(0f, 1f)] private float _volumeRatio = 0.7f;
        [SerializeField, Min(0f)] private float _transitionSeconds = 0.5f;

        public float CutoffHz
        {
            get { return _cutoffHz; }
        }

        public float VolumeRatio
        {
            get { return _volumeRatio; }
        }

        public float TransitionSeconds
        {
            get { return _transitionSeconds; }
        }
    }
}
