using UnityEngine;

namespace Game.Common
{
    // 효과음 하나. 에셋 이름은 기획서 15-1 사운드 ID(예: sfx_ui_click)와 같게 둔다.
    [CreateAssetMenu(fileName = "sfx_new", menuName = "DiceTower/Audio/SFX")]
    public sealed class SfxData : ScriptableObject
    {
        private const float DefaultPitch = 1f;

        [Tooltip("여러 개면 재생할 때마다 하나를 무작위로 고른다.")]
        [SerializeField] private AudioClip[] _clips;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        [SerializeField] private bool _useRandomVolume;
        [SerializeField, Range(0f, 1f), ToggledBy(nameof(_useRandomVolume))] private float _minVolume = 0.8f;
        [SerializeField, Range(0f, 1f), ToggledBy(nameof(_useRandomVolume))] private float _maxVolume = 1f;

        [SerializeField] private bool _useRandomPitch;
        [SerializeField, Range(0.1f, 3f), ToggledBy(nameof(_useRandomPitch))] private float _minPitch = 0.9f;
        [SerializeField, Range(0.1f, 3f), ToggledBy(nameof(_useRandomPitch))] private float _maxPitch = 1.1f;

        [SerializeField] private bool _useVoiceLimit;
        [SerializeField, Min(1), ToggledBy(nameof(_useVoiceLimit))] private int _maxVoices = 4;

        public bool HasClip
        {
            get { return _clips != null && System.Array.Exists(_clips, clip => clip != null); }
        }

        public bool UseVoiceLimit
        {
            get { return _useVoiceLimit; }
        }

        public int MaxVoices
        {
            get { return _maxVoices; }
        }

        // 비어 있는 칸은 건너뛰고 고른다. HasClip이 false면 null.
        public AudioClip PickClip()
        {
            if (!HasClip)
            {
                return null;
            }

            AudioClip clip;
            do
            {
                clip = _clips[Random.Range(0, _clips.Length)];
            }
            while (clip == null);

            return clip;
        }

        public float PickVolume()
        {
            return _useRandomVolume ? Random.Range(_minVolume, _maxVolume) : _volume;
        }

        public float PickPitch()
        {
            return _useRandomPitch ? Random.Range(_minPitch, _maxPitch) : DefaultPitch;
        }

        private void OnValidate()
        {
            _maxVolume = Mathf.Max(_minVolume, _maxVolume);
            _maxPitch = Mathf.Max(_minPitch, _maxPitch);
        }
    }
}
