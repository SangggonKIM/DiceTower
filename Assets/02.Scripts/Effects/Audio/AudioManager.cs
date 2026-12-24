using Game.Common;
using Game.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Effects
{
    // 모든 사운드 재생과 사용자 볼륨의 입구. LoginScene 루트에 하나 두면 씬이 바뀌어도 남는다.
    // 쓰는 쪽은 ISfxPlayer / ISfxLoopPlayer / ISfxLoopVoicePlayer / IBgmPlayer / IBgmMuffler / IBgmDucker / IAudioVolume으로 주입받는다.
    public sealed class AudioManager : SingletonBehaviour<AudioManager>, ISfxPlayer, ISfxLoopPlayer, ISfxLoopVoicePlayer, IBgmPlayer, IBgmMuffler, IBgmDucker, IAudioVolume
    {
        private const string MasterVolumeParameter = "MasterVolume";
        private const string BgmVolumeParameter = "BGMVolume";
        private const string SfxVolumeParameter = "SFXVolume";
        private const float MinLinearVolume = 0.0001f;
        private const float DecibelsPerDecade = 20f;

        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private AudioMixerGroup _bgmGroup;
        [SerializeField] private AudioMixerGroup _sfxGroup;
        [SerializeField, Min(1)] private int _maxSfxVoices = 16;
        [Tooltip("함께 이어질 수 있는 루프 효과음 수. 짧은 효과음과 자리를 나눠 써서 서로 끊지 않는다.")]
        [SerializeField, Min(1)] private int _maxSfxLoops = 4;
        [SerializeField, Range(0f, 1f)] private float _masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _bgmVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _sfxVolume = 1f;
        [SerializeField] private BgmMuffleSettings _bgmMuffleSettings = new BgmMuffleSettings();
        [SerializeField] private BgmDuckSettings _bgmDuckSettings = new BgmDuckSettings();

        private SfxVoicePool _sfxVoices;
        private SfxLoopVoicePool _sfxLoopVoices;
        private SfxLoopChannel _sfxLoop;
        private BgmChannel _bgmChannel;
        private BgmMuffler _bgmMuffler;
        private BgmDucker _bgmDucker;
        private bool _canApplyVolume;

        public int PlayingSfxCount
        {
            get { return _sfxVoices.CountPlayingVoices(); }
        }

        // 0~1 → dB. 0은 -80dB(무음).
        public static float ConvertToDecibel(float volume)
        {
            return Mathf.Log10(Mathf.Max(volume, MinLinearVolume)) * DecibelsPerDecade;
        }

        public static float ConvertToLinearVolume(float decibels)
        {
            return Mathf.Pow(10f, decibels / DecibelsPerDecade);
        }

        public void PlaySfx(SfxData sfx)
        {
            PlaySfx(sfx, SfxShape.Original, SfxSpan.Whole);
        }

        public void PlaySfx(SfxData sfx, SfxShape shape)
        {
            PlaySfx(sfx, shape, SfxSpan.Whole);
        }

        public void PlaySfx(SfxData sfx, SfxShape shape, SfxSpan span)
        {
            if (TryPickSfxClip(sfx, out AudioClip clip))
            {
                _sfxVoices.Play(sfx, clip, shape, span);
            }
        }

        public void StopSfx(SfxData sfx)
        {
            _sfxVoices.Stop(sfx);
        }

        public void StopSfx(SfxData sfx, float fadeSeconds)
        {
            _sfxVoices.Stop(sfx, fadeSeconds);
        }

        public void PlaySfxLoop(SfxData sfx)
        {
            if (TryPickSfxClip(sfx, out AudioClip clip))
            {
                _sfxLoop.Play(sfx, clip);
            }
        }

        public void ShapeSfxLoop(SfxShape shape)
        {
            _sfxLoop.SetShape(shape);
        }

        public void StopSfxLoop()
        {
            _sfxLoop.Stop();
        }

        public SfxLoopHandle StartSfxLoop(SfxData sfx, SfxShape shape)
        {
            return TryPickSfxClip(sfx, out AudioClip clip) ? _sfxLoopVoices.Start(sfx, clip, shape) : SfxLoopHandle.None;
        }

        public void ShapeSfxLoop(SfxLoopHandle loop, SfxShape shape)
        {
            _sfxLoopVoices.SetShape(loop, shape);
        }

        public void StopSfxLoop(SfxLoopHandle loop, float fadeSeconds)
        {
            _sfxLoopVoices.Stop(loop, fadeSeconds);
        }

        public void PlayBgm(BgmData bgm)
        {
            RequestBgm(bgm, false);
        }

        public void PlayBgmLoop(BgmData bgm)
        {
            RequestBgm(bgm, true);
        }

        public void StopBgm()
        {
            _bgmChannel.Stop();
        }

        public void SetBgmMuffled(bool isMuffled)
        {
            _bgmMuffler.SetMuffled(isMuffled);
        }

        public void DuckBgm()
        {
            _bgmDucker.Duck();
        }

        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            ApplyVolume(MasterVolumeParameter, _masterVolume);
        }

        public void SetBgmVolume(float volume)
        {
            _bgmVolume = Mathf.Clamp01(volume);
            ApplyVolume(BgmVolumeParameter, _bgmVolume);
        }

        public void SetSfxVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
            ApplyVolume(SfxVolumeParameter, _sfxVolume);
        }

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this)
            {
                return;
            }

            DontDestroyOnLoad(gameObject);
            _sfxVoices = new SfxVoicePool(transform, _sfxGroup, _maxSfxVoices);
            _sfxLoopVoices = new SfxLoopVoicePool(transform, _sfxGroup, _maxSfxLoops);
            _sfxLoop = new SfxLoopChannel(_sfxLoopVoices);
            _bgmChannel = new BgmChannel(transform, _bgmGroup, CreateBgmLoopPoint(), this);
            _bgmMuffler = new BgmMuffler(_bgmMuffleSettings, _bgmChannel, CreateBgmLowPass(_bgmChannel), this);
            _bgmDucker = new BgmDucker(_bgmDuckSettings, _bgmChannel, this);
        }

        private static IBgmLoopPoint CreateBgmLoopPoint()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new WebAudioBgmLoopPoint();
#else
            return new WholeClipBgmLoopPoint();
#endif
        }

        private static IBgmLowPass CreateBgmLowPass(BgmChannel bgmChannel)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new WebAudioBgmLowPass();
#else
            return new AudioFilterBgmLowPass(bgmChannel.Sources);
#endif
        }

        // AudioMixer.SetFloat은 Awake에서 적용되지 않을 수 있어서, Start 전에 받은 값은 모아 두었다가 여기서 한 번에 넣는다.
        private void Start()
        {
            if (Instance != this)
            {
                return;
            }

            _canApplyVolume = true;
            ApplyVolume(MasterVolumeParameter, _masterVolume);
            ApplyVolume(BgmVolumeParameter, _bgmVolume);
            ApplyVolume(SfxVolumeParameter, _sfxVolume);
        }

        private void Update()
        {
            _sfxVoices?.AdvanceFades();
            _sfxLoopVoices?.AdvanceFades(Time.unscaledDeltaTime);
        }

        private bool TryPickSfxClip(SfxData sfx, out AudioClip clip)
        {
            clip = null;
            if (sfx == null)
            {
                Debug.LogWarning("PlaySfx: SfxData가 비어 있어 재생하지 않았습니다.", this);
                return false;
            }

            clip = sfx.PickClip();
            if (clip == null)
            {
                Debug.LogWarning($"PlaySfx: {sfx.name}에 AudioClip이 없어 재생하지 않았습니다.", sfx);
                return false;
            }

            return true;
        }

        private void RequestBgm(BgmData bgm, bool isIntroSkipped)
        {
            if (bgm == null)
            {
                Debug.LogWarning("PlayBgm: BgmData가 비어 있어 재생하지 않았습니다.", this);
                return;
            }

            if (bgm.Clip == null)
            {
                Debug.LogWarning($"PlayBgm: {bgm.name}에 AudioClip이 없어 재생하지 않았습니다.", bgm);
                return;
            }

            _bgmChannel.Play(bgm, isIntroSkipped);
        }

        private void ApplyVolume(string parameter, float volume)
        {
            if (!_canApplyVolume)
            {
                return;
            }

            if (!_mixer.SetFloat(parameter, ConvertToDecibel(volume)))
            {
                Debug.LogWarning($"AudioMixer {_mixer.name}에 노출 파라미터 {parameter}가 없습니다.", this);
            }
        }
    }
}
