using System.Collections;
using Game.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Effects
{
    // 배경음 전환: 지금 곡을 그 곡의 페이드 아웃 설정으로 내리고, 새 곡을 그 곡의 페이드 인 설정으로 올린다.
    // 페이드 중에 새 요청이 오면 진행 중인 페이드를 버리고 지금 볼륨에서 마지막 요청을 따른다.
    // 히트스톱(timeScale 0) 중에도 흐르도록 실제 시간으로 페이드한다. 사용자 볼륨은 믹서가 맡는다.
    public sealed class BgmChannel
    {
        private const float SilentVolume = 0f;
        // 인트로와 루프를 같은 오디오 시계에 예약할 여유. 0이면 인트로 시작만 한 버퍼 밀려 이음매가 벌어진다.
        private const double ScheduleLeadSeconds = 0.1;

        private readonly AudioSource _introSource;
        private readonly AudioSource _loopSource;
        private readonly IBgmLoopPoint _loopPoint;
        private readonly MonoBehaviour _coroutineHost;
        private BgmData _playingBgm;
        private BgmData _requestedBgm;
        private Coroutine _transition;
        private float _fadeVolume;
        private float _muffleVolume = 1f;
        private float _duckVolume = 1f;

        public BgmChannel(Transform parent, AudioMixerGroup output, IBgmLoopPoint loopPoint, MonoBehaviour coroutineHost)
        {
            _introSource = CreateSource("BgmIntroVoice", parent, output);
            _loopSource = CreateSource("BgmLoopVoice", parent, output);
            _loopPoint = loopPoint;
            _coroutineHost = coroutineHost;
        }

        public AudioSource[] Sources
        {
            get { return new[] { _introSource, _loopSource }; }
        }

        private bool IsPlaying
        {
            get { return _introSource.isPlaying || _loopSource.isPlaying; }
        }

        public void Play(BgmData bgm, bool isIntroSkipped)
        {
            bool isAlreadyRequested = bgm == _requestedBgm && (_transition != null || IsPlaying);
            if (isAlreadyRequested)
            {
                return;
            }

            StartTransition(bgm, isIntroSkipped);
        }

        public void Stop()
        {
            if (_requestedBgm != null)
            {
                StartTransition(null, false);
            }
        }

        public void SetMuffleVolume(float muffleVolume)
        {
            _muffleVolume = muffleVolume;
            ApplyVolume();
        }

        public void SetDuckVolume(float duckVolume)
        {
            _duckVolume = duckVolume;
            ApplyVolume();
        }

        private static AudioSource CreateSource(string voiceName, Transform parent, AudioMixerGroup output)
        {
            var voiceObject = new GameObject(voiceName);
            voiceObject.transform.SetParent(parent, false);
            var source = voiceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = output;
            return source;
        }

        private void StartTransition(BgmData bgm, bool isIntroSkipped)
        {
            if (_transition != null)
            {
                _coroutineHost.StopCoroutine(_transition);
            }

            bool hasUnplayedRequest = _requestedBgm != null && _requestedBgm != _playingBgm && _requestedBgm != bgm;
            if (hasUnplayedRequest)
            {
                BgmClipLoader.Unload(_requestedBgm);
            }

            _requestedBgm = bgm;
            _transition = _coroutineHost.StartCoroutine(TransitionTo(bgm, isIntroSkipped));
        }

        private IEnumerator TransitionTo(BgmData nextBgm, bool isIntroSkipped)
        {
            if (nextBgm != null)
            {
                BgmClipLoader.Load(nextBgm);
            }

            if (_playingBgm != null && _playingBgm != nextBgm)
            {
                yield return FadeVolume(SilentVolume, _playingBgm.FadeOutSeconds, _playingBgm.Volume);
                StopPlayingBgm();
            }

            if (nextBgm != null)
            {
                while (BgmClipLoader.IsLoading(nextBgm) || !AudioOutputState.IsRunning)
                {
                    yield return null;
                }

                StartBgmIfNeeded(nextBgm, isIntroSkipped);
                yield return FadeVolume(nextBgm.Volume, nextBgm.FadeInSeconds, nextBgm.Volume);
            }

            _transition = null;
        }

        private void StopPlayingBgm()
        {
            _introSource.Stop();
            _loopSource.Stop();
            _introSource.clip = null;
            _loopSource.clip = null;
            BgmClipLoader.Unload(_playingBgm);
            _playingBgm = null;
        }

        private void StartBgmIfNeeded(BgmData bgm, bool isIntroSkipped)
        {
            if (_playingBgm == bgm && IsPlaying)
            {
                return;
            }

            _playingBgm = bgm;
            _fadeVolume = bgm.FadeInSeconds > 0f ? SilentVolume : bgm.Volume;
            ApplyVolume();

            _loopSource.clip = bgm.Clip;
            _loopSource.loop = bgm.IsLooping;
            _loopPoint.SetLoopOverlap(bgm.LoopOverlapSeconds);
            AudioClip introClip = isIntroSkipped ? null : bgm.IntroClip;
            if (introClip == null)
            {
                _loopSource.Play();
                return;
            }

            double introStartTime = AudioSettings.dspTime + ScheduleLeadSeconds;
            double introSeconds = (double)introClip.samples / introClip.frequency;
            _introSource.clip = introClip;
            _introSource.PlayScheduled(introStartTime);
            _loopSource.PlayScheduled(introStartTime + introSeconds - bgm.LoopOverlapSeconds);
        }

        // 전체 페이드 시간 중 남은 볼륨 차이만큼만 쓴다. 중간에서 이어받아도 같은 속도로 움직인다.
        private IEnumerator FadeVolume(float targetVolume, float fullFadeSeconds, float fullVolumeRange)
        {
            float startVolume = _fadeVolume;
            float fadeSeconds = fullVolumeRange > 0f ? fullFadeSeconds * Mathf.Abs(targetVolume - startVolume) / fullVolumeRange : 0f;
            for (float elapsed = 0f; elapsed < fadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                _fadeVolume = Mathf.Lerp(startVolume, targetVolume, elapsed / fadeSeconds);
                ApplyVolume();
                yield return null;
            }

            _fadeVolume = targetVolume;
            ApplyVolume();
        }

        private void ApplyVolume()
        {
            float volume = _fadeVolume * _muffleVolume * _duckVolume;
            _introSource.volume = volume;
            _loopSource.volume = volume;
        }
    }
}
