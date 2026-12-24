using System;
using UnityEngine;

namespace Game.Common
{
    // sfx_bonus_hit은 같은 간격으로 세 번 때리는 드르릉 소리, sfx_score_rise는 거의 같은 간격으로 울리는 띠리링 소리다.
    // 다음 줄까지 시간이 모자라면 그 안에 들어가는 타격까지만 들려줘서, 줄이 몰려도 소리가 뭉개지지 않는다.
    [Serializable]
    public sealed class ScoreBonusTimings
    {
        [Tooltip("sfx_bonus_hit의 타격과 타격 사이(클립 원래 음높이 기준). 음이 오르면 그만큼 짧아진다.")]
        [SerializeField, Min(0.01f)] private float _beatSeconds = 0.122f;
        [SerializeField, Min(1)] private int _beatCount = 3;
        [Tooltip("다음 줄이 나오기 전에 타격 사이 간격의 이 비율만큼은 울릴 수 있어야 그 타격을 낸다. 낮추면 줄이 몰릴 때도 더 드르릉거린다.")]
        [SerializeField, Range(0.1f, 1f)] private float _minLastBeatRatio = 0.6f;
        [Tooltip("중간에 끊을 때, 다음 타격이 나기 전에 이만큼 앞에서 줄이기 시작해 이만큼 앞에서 끝낸다.")]
        [SerializeField, Min(0f)] private float _fadeStartBeforeNextBeat = 0.05f;
        [SerializeField, Min(0f)] private float _endBeforeNextBeat = 0.02f;
        [Tooltip("보너스 줄마다 소리를 올리는 규칙.")]
        [SerializeField] private PitchLadderData _pitchLadder;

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
            int fittingBeats = Mathf.FloorToInt((secondsUntilNext / BeatSecondsAtRow(bonusIndex)) + 1f - _minLastBeatRatio);
            return Mathf.Clamp(fittingBeats, 1, _beatCount);
        }

        public SfxSpan SpanOfBeats(int beatCount)
        {
            float nextBeatSeconds = beatCount * _beatSeconds;
            return new SfxSpan(0f, nextBeatSeconds - _fadeStartBeforeNextBeat, nextBeatSeconds - _endBeforeNextBeat);
        }
    }
}
