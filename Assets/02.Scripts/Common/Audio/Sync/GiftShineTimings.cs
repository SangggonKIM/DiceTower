using System;
using UnityEngine;

namespace Game.Common
{
    // 선물 상자가 열릴 때 띠링 한 음을 촘촘히 올려 쳐서 빛이 퍼지는 "샤라랑"을 만든다. 상자 여는 소리의 타격이 지난 뒤에 시작한다.
    [Serializable]
    public sealed class GiftShineTimings
    {
        [SerializeField, Min(0f)] private float _startSeconds = 0.1f;
        [SerializeField, Min(0.01f)] private float _noteGapSeconds = 0.05f;
        [Tooltip("차례로 치는 음(클립 원래 음에서 몇 반음 위인지). AudioSource 피치 한계가 3배(약 19반음)다.")]
        [SerializeField] private float[] _noteSemitones = { 0f, 4f, 7f, 9f, 12f, 16f, 19f };
        [Tooltip("마지막 음의 세기. 올라갈수록 이 값까지 작아져 높은 음이 따갑지 않다.")]
        [SerializeField, Range(0f, 1f)] private float _lastNoteVolume = 0.6f;

        public int NoteCount
        {
            get { return _noteSemitones.Length; }
        }

        public float SecondsAtNote(int noteIndex)
        {
            return _startSeconds + (noteIndex * _noteGapSeconds);
        }

        public SfxShape ShapeAtNote(int noteIndex)
        {
            float progress = noteIndex / Mathf.Max(1f, _noteSemitones.Length - 1f);
            return new SfxShape(Mathf.Lerp(1f, _lastNoteVolume, progress), Semitones.ConvertToPitchScale(_noteSemitones[noteIndex]));
        }
    }
}
