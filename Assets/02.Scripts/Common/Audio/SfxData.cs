using UnityEngine;

namespace Game.Common
{
    // 효과음 하나. 에셋 이름은 기획서 15-1 사운드 ID(예: sfx_ui_click)와 같게 둔다.
    [CreateAssetMenu(fileName = "sfx_new", menuName = "DiceTower/Audio/SFX")]
    public sealed class SfxData : ScriptableObject
    {
        [Tooltip("여러 개면 재생할 때마다 하나를 무작위로 고른다.")]
        [SerializeField] private AudioClip[] _clips;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField, Range(0.1f, 3f)] private float _pitch = 1f;
        [Tooltip("타격: 클립 시작부터 핵심 소리가 나는 시점까지의 시간(초). 화면의 핵심 프레임을 여기에 맞춘다.")]
        [SerializeField, Min(0f)] private float _hitSeconds;

        [SerializeField] private bool _useRandomVolume;
        [SerializeField, Range(0f, 1f), ToggledBy(nameof(_useRandomVolume))] private float _minVolume = 0.8f;
        [SerializeField, Range(0f, 1f), ToggledBy(nameof(_useRandomVolume))] private float _maxVolume = 1f;

        [SerializeField] private bool _useRandomPitch;
        [SerializeField, Range(0.1f, 3f), ToggledBy(nameof(_useRandomPitch))] private float _minPitch = 0.9f;
        [SerializeField, Range(0.1f, 3f), ToggledBy(nameof(_useRandomPitch))] private float _maxPitch = 1.1f;

        [SerializeField] private bool _useVoiceLimit;
        [SerializeField, Min(1), ToggledBy(nameof(_useVoiceLimit))] private int _maxVoices = 4;
        [Tooltip("동시 재생 수가 찼을 때, 가장 오래된 소리도 이만큼 울리지 않았으면 끊지 않고 새 소리를 버린다. 엔딩 폭죽처럼 쉴 새 없이 몰리는 소리가 잘게 끊기지 않게 한다.")]
        [SerializeField, Range(0f, 1f), ToggledBy(nameof(_useVoiceLimit))] private float _minHeardSeconds;

        [Tooltip("주사위 수백 개처럼 한꺼번에 몰리는 소리가 뭉개지지 않게, 이 간격 안에 다시 요청하면 재생하지 않는다.")]
        [SerializeField] private bool _useMinInterval;
        [SerializeField, Range(0f, 0.5f), ToggledBy(nameof(_useMinInterval))] private float _minIntervalSeconds = 0.04f;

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

        public float MinHeardSeconds
        {
            get { return _minHeardSeconds; }
        }

        public float MinIntervalSeconds
        {
            get { return _useMinInterval ? _minIntervalSeconds : 0f; }
        }

        // SO를 연결하지 않은 자리도 연출은 그대로 흘러야 해서 null을 받는다.
        public static float HitSecondsOf(SfxData sfx)
        {
            return sfx == null ? 0f : sfx._hitSeconds;
        }

        // 이 SO의 볼륨 대신 정해진 볼륨으로 낼 때 쓴다.
        public static SfxShape ShapeAtVolume(SfxData sfx, float volume, float pitchScale)
        {
            float baseVolume = sfx == null ? 0f : sfx._volume;
            return new SfxShape(baseVolume > 0f ? volume / baseVolume : 0f, pitchScale);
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

        public float PickPitch(bool isExact)
        {
            return _useRandomPitch && !isExact ? Random.Range(_minPitch, _maxPitch) : _pitch;
        }

        // Preload Audio Data가 꺼진 클립도 첫 재생 전에 풀어 두게 한다.
        public void LoadClips()
        {
            foreach (AudioClip clip in _clips)
            {
                if (clip != null && clip.loadState == AudioDataLoadState.Unloaded)
                {
                    clip.LoadAudioData();
                }
            }
        }

        private void OnValidate()
        {
            _maxVolume = Mathf.Max(_minVolume, _maxVolume);
            _maxPitch = Mathf.Max(_minPitch, _maxPitch);
        }
    }
}
