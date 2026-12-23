using UnityEngine;

namespace Game.Common
{
    // 배경음 한 곡. 에셋 이름은 기획서 15-1 사운드 ID(예: bgm_main)와 같게 둔다.
    [CreateAssetMenu(fileName = "bgm_new", menuName = "DiceTower/Audio/BGM")]
    public sealed class BgmData : ScriptableObject
    {
        [Tooltip("비워 두면 처음부터 아래 클립을 재생한다. 있으면 한 번만 재생하고 끊김 없이 아래 클립으로 넘어간다.")]
        [SerializeField] private AudioClip _introClip;
        [SerializeField] private AudioClip _clip;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField] private bool _isLooping = true;
        [Tooltip("루프 클립 앞부분을 클립 끝에도 겹쳐 넣은 길이(초). 인트로 끝과 루프 시작도 이만큼 겹쳐 재생한다. 겹친 부분이 없으면 0.")]
        [SerializeField, Min(0f)] private float _loopOverlapSeconds;

        [SerializeField] private bool _useFadeIn;
        [SerializeField, Min(0f), ToggledBy(nameof(_useFadeIn))] private float _fadeInSeconds = 1f;

        [SerializeField] private bool _useFadeOut;
        [SerializeField, Min(0f), ToggledBy(nameof(_useFadeOut))] private float _fadeOutSeconds = 1f;

        public AudioClip IntroClip
        {
            get { return _introClip; }
        }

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

        public float LoopOverlapSeconds
        {
            get { return _loopOverlapSeconds; }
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
