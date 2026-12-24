using System;
using UnityEngine;

namespace Game.Common
{
    // sfx_bonus_hit은 같은 간격으로 세 번 때리는 드르릉 소리다. sfx_score_rise는 띠링 한 음이라, 음을 올려 가며 이어 쳐서 띠리링을 만든다.
    // 다음 줄까지 시간이 모자라면 그 안에 들어가는 타격과 음까지만 들려줘서, 줄이 몰려도 소리가 뭉개지지 않는다.
    [Serializable]
    public sealed class ScoreBonusTimings
    {
        [Tooltip("sfx_bonus_hit의 타격과 타격 사이(클립 원래 음높이 기준). 음이 오르면 그만큼 짧아진다.")]
        [SerializeField, Min(0.01f)] private float _beatSeconds = 0.122f;
        [SerializeField, Min(1)] private int _beatCount = 3;
        [Tooltip("다음 줄이 나오기 전에 타격(음) 사이 간격의 이 비율만큼은 울릴 수 있어야 그 타격(음)을 낸다. 낮추면 줄이 몰릴 때도 더 드르릉거린다.")]
        [SerializeField, Range(0.1f, 1f)] private float _minLastBeatRatio = 0.6f;
        [Tooltip("중간에 끊을 때, 다음 타격이 나기 전에 이만큼 앞에서 줄이기 시작해 이만큼 앞에서 끝낸다.")]
        [SerializeField, Min(0f)] private float _fadeStartBeforeNextBeat = 0.05f;
        [SerializeField, Min(0f)] private float _endBeforeNextBeat = 0.02f;
        [Tooltip("보너스 줄마다 소리를 올리는 규칙.")]
        [SerializeField] private PitchLadderData _pitchLadder;
        [Tooltip("배수 줄(xN) 하나에서 띠링이 차례로 올라가는 음(그 줄의 첫 음에서 몇 반음 위인지). 기본값은 도-미-솔-도-미.")]
        [SerializeField] private float[] _riseSemitones = { 0f, 4f, 7f, 12f, 16f };
        [Tooltip("드르릉 한 박에 띠링을 몇 번 치는지. 2면 다섯째 음이 셋째 박과 함께 난다.")]
        [SerializeField, Min(1)] private int _riseNotesPerBeat = 2;

        public SfxShape ShapeAtRow(int bonusIndex)
        {
            return _pitchLadder == null ? SfxShape.Original : _pitchLadder.ShapeAtStep(bonusIndex);
        }

        public float BeatSecondsAtRow(int bonusIndex)
        {
            return _beatSeconds / ShapeAtRow(bonusIndex).PitchScale;
        }

        public int CountBeatsThatFit(int bonusIndex, float secondsUntilNext)
        {
            return CountHitsThatFit(BeatSecondsAtRow(bonusIndex), secondsUntilNext, _beatCount);
        }

        public SfxSpan SpanOfBeats(int beatCount)
        {
            float nextBeatSeconds = beatCount * _beatSeconds;
            return new SfxSpan(0f, nextBeatSeconds - _fadeStartBeforeNextBeat, nextBeatSeconds - _endBeforeNextBeat);
        }

        public float RiseNoteSecondsAtRow(int bonusIndex)
        {
            return BeatSecondsAtRow(bonusIndex) / _riseNotesPerBeat;
        }

        public int CountRiseNotesThatFit(int bonusIndex, float secondsUntilNext)
        {
            return CountHitsThatFit(RiseNoteSecondsAtRow(bonusIndex), secondsUntilNext, _riseSemitones.Length);
        }

        public SfxShape RiseShapeAt(int bonusIndex, int noteIndex)
        {
            SfxShape rowShape = ShapeAtRow(bonusIndex);
            return new SfxShape(rowShape.VolumeScale, rowShape.PitchScale * Semitones.ConvertToPitchScale(_riseSemitones[noteIndex]));
        }

        private int CountHitsThatFit(float gapSeconds, float secondsUntilNext, int maxHits)
        {
            int fittingHits = Mathf.FloorToInt((secondsUntilNext / gapSeconds) + 1f - _minLastBeatRatio);
            return Mathf.Clamp(fittingHits, 1, maxHits);
        }
    }
}
