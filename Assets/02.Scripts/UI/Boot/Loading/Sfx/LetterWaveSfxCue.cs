using System;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // LOADING 글자가 물결을 타고 하나씩 솟을 때 나는 소리. 첫 물결에서만 난다.
    [Serializable]
    public sealed class LetterWaveSfxCue
    {
        [Tooltip("비워 두면 이 연출에서는 글자 소리를 내지 않는다.")]
        [SerializeField] private SfxData _sfx;
        [SerializeField, Min(0)] private int _maxNotes = 3;
        [SerializeField] private PitchRise _pitch;

        public SfxData Sfx
        {
            get { return _sfx; }
        }

        public bool HasNote(int note)
        {
            return _sfx != null && note < _maxNotes;
        }

        public SfxShape ShapeAt(int note)
        {
            return SfxShape.AtPitch(1f, _pitch.PitchAt(note));
        }
    }
}
