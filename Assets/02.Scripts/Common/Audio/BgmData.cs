using UnityEngine;

namespace Game.Common
{
    // 배경음 한 곡. 에셋 이름은 기획서 15-1 사운드 ID(예: bgm_main)와 같게 둔다.
    [CreateAssetMenu(fileName = "bgm_new", menuName = "DiceTower/Audio/BGM")]
    public sealed class BgmData : ScriptableObject
    {
        [SerializeField] private AudioClip _clip;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField] private bool _isLooping = true;

        [SerializeField] private bool _useFadeIn;
        [SerializeField, Min(0f), ToggledBy(nameof(_useFadeIn))] private float _fadeInSeconds = 1f;

        [SerializeField] private bool _useFadeOut;
        [SerializeField, Min(0f), ToggledBy(nameof(_useFadeOut))] private float _fadeOutSeconds = 1f;

        public AudioClip Clip
        {
            get { return _clip; }
        }

        public float Volume
        {
            get { return _volume; }
        }

        public bool IsLooping
        {
            get { return _isLooping; }
        }

        // 토글이 꺼져 있으면 0초(즉시).
        public float FadeInSeconds
        {
            get { return _useFadeIn ? _fadeInSeconds : 0f; }
        }

        public float FadeOutSeconds
        {
            get { return _useFadeOut ? _fadeOutSeconds : 0f; }
        }
    }
}
