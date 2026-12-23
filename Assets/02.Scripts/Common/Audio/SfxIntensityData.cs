using UnityEngine;

namespace Game.Common
{
    // 세기(0~1)에 따라 볼륨과 음높이를 바꾸는 규칙. 흔들기 게이지, 착지 속도에 쓴다.
    [CreateAssetMenu(fileName = "sfx_intensity_new", menuName = "DiceTower/Audio/SFX Intensity")]
    public sealed class SfxIntensityData : ScriptableObject
    {
        [Header("세기 0 → 1")]
        [SerializeField, Range(0f, 1f)] private float _weakVolume = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _strongVolume = 1f;
        [SerializeField, Range(-12f, 12f)] private float _weakSemitones = -2f;
        [SerializeField, Range(-12f, 12f)] private float _strongSemitones = 2f;

        public SfxShape ShapeAtIntensity(float intensity)
        {
            float semitones = Mathf.Lerp(_weakSemitones, _strongSemitones, intensity);
            return new SfxShape(Mathf.Lerp(_weakVolume, _strongVolume, intensity), Semitones.ConvertToPitchScale(semitones));
        }
    }
}
