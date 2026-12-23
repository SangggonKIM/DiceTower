using System.Collections;
using Game.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Effects
{
    public sealed class SfxLoopChannel
    {
        // 파형 중간에서 뚝 끊으면 "틱" 잡음이 나므로 아주 짧게 줄인다.
        private const float StopFadeSeconds = 0.06f;

        private readonly AudioSource _source;
        private readonly MonoBehaviour _coroutineHost;
        private SfxData _playingSfx;
        private float _baseVolume;
        private float _basePitch;
        private Coroutine _stopFade;

        public SfxLoopChannel(Transform parent, AudioMixerGroup output, MonoBehaviour coroutineHost)
        {
            _coroutineHost = coroutineHost;
            var loopObject = new GameObject("SfxLoop");
            loopObject.transform.SetParent(parent, false);
            _source = loopObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = true;
            _source.outputAudioMixerGroup = output;
        }

        public void Play(SfxData sfx, AudioClip clip)
        {
            if (_playingSfx == sfx)
            {
                return;
            }

            CancelStopFade();
            _playingSfx = sfx;
            _baseVolume = sfx.PickVolume();
            _basePitch = sfx.PickPitch();
            _source.Stop();
            _source.clip = clip;
            SetShape(SfxShape.Original);
            _source.Play();
        }

        public void SetShape(SfxShape shape)
        {
            if (_playingSfx == null)
            {
                return;
            }

            _source.volume = _baseVolume * shape.VolumeScale;
            _source.pitch = _basePitch * shape.PitchScale;
        }

        public void Stop()
        {
            // 게임을 끌 때는 AudioManager가 먼저 사라져 있을 수 있다.
            if (_playingSfx == null || _source == null)
            {
                return;
            }

            _playingSfx = null;
            _stopFade = _coroutineHost.StartCoroutine(FadeOutAndStop());
        }

        private IEnumerator FadeOutAndStop()
        {
            float startVolume = _source.volume;
            for (float elapsed = 0f; elapsed < StopFadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                _source.volume = startVolume * (1f - (elapsed / StopFadeSeconds));
                yield return null;
            }

            _source.Stop();
            _stopFade = null;
        }

        private void CancelStopFade()
        {
            if (_stopFade != null)
            {
                _coroutineHost.StopCoroutine(_stopFade);
                _stopFade = null;
            }
        }
    }
}
