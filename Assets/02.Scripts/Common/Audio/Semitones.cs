using UnityEngine;

namespace Game.Common
{
    public static class Semitones
    {
        private const float SemitonesPerOctave = 12f;

        // 한 옥타브(12반음) 올라갈 때마다 재생 속도가 두 배가 된다.
        public static float ConvertToPitchScale(float semitones)
        {
            return Mathf.Pow(2f, semitones / SemitonesPerOctave);
        }
    }
}
