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

        private readonly AudioSource _source;
        private readonly MonoBehaviour _coroutineHost;
        private BgmData _loadedBgm;
        private BgmData _requestedBgm;
        private Coroutine _transition;

        public BgmChannel(Transform parent, AudioMixerGroup output, MonoBehaviour coroutineHost)
        {
            var bgmObject = new GameObject("BgmVoice");
            bgmObject.transform.SetParent(parent, false);
            _source = bgmObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.outputAudioMixerGroup = output;
            _coroutineHost = coroutineHost;
        }

        public void Play(BgmData bgm)
        {
            bool isAlreadyRequested = bgm == _requestedBgm && (_transition != null || _source.isPlaying);
            if (isAlreadyRequested)
            {
                return;
            }

            StartTransition(bgm);
        }

        public void Stop()
        {
            if (_requestedBgm == null && _transition == null)
            {
                _source.Stop();
                return;
            }

            StartTransition(null);
        }

        private void StartTransition(BgmData bgm)
        {
            _requestedBgm = bgm;
            if (_transition != null)
            {
                _coroutineHost.StopCoroutine(_transition);
            }

            _transition = _coroutineHost.StartCoroutine(TransitionTo(bgm));
        }

        private IEnumerator TransitionTo(BgmData nextBgm)
        {
            bool isSwitching = _loadedBgm != null && _loadedBgm != nextBgm && _source.isPlaying;
            if (isSwitching || nextBgm == null)
            {
                float fadeOutSeconds = _loadedBgm == null ? 0f : _loadedBgm.FadeOutSeconds;
                float fullVolume = _loadedBgm == null ? 0f : _loadedBgm.Volume;
                yield return FadeVolume(SilentVolume, fadeOutSeconds, fullVolume);
                _source.Stop();
                _loadedBgm = null;
            }

            if (nextBgm != null)
            {
                StartClipIfNeeded(nextBgm);
                yield return FadeVolume(nextBgm.Volume, nextBgm.FadeInSeconds, nextBgm.Volume);
            }

            _transition = null;
        }

        private void StartClipIfNeeded(BgmData bgm)
        {
            if (_loadedBgm == bgm && _source.isPlaying)
            {
                return;
            }

            _loadedBgm = bgm;
            _source.clip = bgm.Clip;
            _source.loop = bgm.IsLooping;
            _source.volume = bgm.FadeInSeconds > 0f ? SilentVolume : bgm.Volume;
            _source.Play();
        }

        // 전체 페이드 시간 중 남은 볼륨 차이만큼만 쓴다. 중간에서 이어받아도 같은 속도로 움직인다.
        private IEnumerator FadeVolume(float targetVolume, float fullFadeSeconds, float fullVolumeRange)
        {
            float startVolume = _source.volume;
            float fadeSeconds = fullVolumeRange > 0f ? fullFadeSeconds * Mathf.Abs(targetVolume - startVolume) / fullVolumeRange : 0f;
            for (float elapsed = 0f; elapsed < fadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                _source.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / fadeSeconds);
                yield return null;
            }

            _source.volume = targetVolume;
        }
    }
}
