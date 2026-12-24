using System;
using UnityEngine;

namespace Game.Common
{
    // 같은 소리가 이어질 때 순번마다 피치를 똑같은 폭으로 올린다. 반음 단위로 올릴 때는 PitchLadderData를 쓴다.
    [Serializable]
    public sealed class PitchRise
    {
        [SerializeField, Range(0.1f, 3f)] private float _startPitch = 1f;
        [SerializeField, Range(0f, 1f)] private float _pitchPerStep;
        [SerializeField, Range(0.1f, 3f)] private float _maxPitch = 3f;

        // 첫 순번은 0이다.
        public float PitchAt(int step)
        {
            return Mathf.Min(_startPitch + (_pitchPerStep * step), _maxPitch);
        }
    }
}
