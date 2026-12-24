using UnityEngine;

namespace Game.Common
{
    // 같은 소리를 이어서 낼 때 한 단계마다 음을 올리는 규칙. 점수가 붙는 소리, 눈 공개 소리가 쓴다.
    [CreateAssetMenu(fileName = "pitch_ladder_new", menuName = "DiceTower/Audio/Pitch Ladder")]
    public sealed class PitchLadderData : ScriptableObject
    {
        [Tooltip("첫 소리의 음높이. 0이면 클립 원래 음, 12면 한 옥타브 위.")]
        [SerializeField, Range(-24f, 24f)] private float _startSemitones;
        [Tooltip("한 단계마다 올라가는 반음 수.")]
        [SerializeField, Range(0f, 4f)] private float _semitonesPerStep = 1f;
        [Tooltip("여기까지 올라가면 더 올라가지 않는다. AudioSource 피치 한계가 3배(약 19반음)다.")]
        [SerializeField, Range(-24f, 19f)] private float _maxSemitones = 12f;

        // 첫 단계는 0이다.
        public SfxShape ShapeAtStep(int step)
        {
            float semitones = Mathf.Min(_startSemitones + (_semitonesPerStep * step), _maxSemitones);
            return new SfxShape(1f, Semitones.ConvertToPitchScale(semitones));
        }

        // 단계가 많아서 도중에 가장 높은 음에 닿으면, 마지막 단계에서 닿도록 음을 나눠 올린다.
        public SfxShape ShapeAtStep(int step, int stepCount)
        {
            float stepsToTop = (_maxSemitones - _startSemitones) / _semitonesPerStep;
            int lastStep = stepCount - 1;
            return ShapeAtStep(lastStep > stepsToTop ? Mathf.FloorToInt(step * stepsToTop / lastStep) : step);
        }
    }
}
