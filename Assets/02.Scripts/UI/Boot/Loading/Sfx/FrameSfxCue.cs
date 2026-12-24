using System;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    [Serializable]
    public sealed class FrameSfxCue
    {
        public const int NoNote = -1;

        [SerializeField] private SfxData _sfx;
        [Tooltip("이 소리가 나는 그림의 장 번호(0부터). 여러 장이면 적힌 순서대로 피치가 오르고, 연출이 되풀이되면 첫 순번으로 돌아간다.")]
        [SerializeField] private int[] _frames;
        [SerializeField] private PitchRise _pitch;
        [Tooltip("이 소리가 나는 순간 바로 멈출 소리. 없으면 비워 둔다.")]
        [SerializeField] private SfxData _cutSfx;

        public SfxData Sfx
        {
            get { return _sfx; }
        }

        public SfxData CutSfx
        {
            get { return _cutSfx; }
        }

        public int NoteAt(int frameIndex)
        {
            int note = Array.IndexOf(_frames, frameIndex);
            return note < 0 ? NoNote : note;
        }

        public SfxShape ShapeAt(int note)
        {
            return SfxShape.AtPitch(1f, _pitch.PitchAt(note));
        }
    }
}
