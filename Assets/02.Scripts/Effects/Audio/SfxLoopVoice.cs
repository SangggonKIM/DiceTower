using Game.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Effects
{
    // 이어지는 소리 한 자리. 멈추라고 하면 볼륨을 줄인 뒤 자리를 비운다.
    public sealed class SfxLoopVoice
    {
        private readonly AudioSource _source;
        private float _baseVolume;
        private float _basePitch;
        private float _stopFadeSeconds;
        private float _stopFadeElapsed;
        private float _stopFadeStartVolume;

        public SfxLoopVoice(Transform parent, AudioMixerGroup output, int voice)
        {
            var loopObject = new GameObject("SfxLoop" + voice);
            loopObject.transform.SetParent(parent, false);
            _source = loopObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = true;
            _source.outputAudioMixerGroup = output;
        }

        public bool IsSounding { get; private set; }

        public bool IsStopping { get; private set; }

        public void Start(SfxData sfx, AudioClip clip, SfxShape shape)
        {
            _baseVolume = sfx.PickVolume();
            _basePitch = sfx.PickPitch(shape.IsPitchExact);
            IsSounding = true;
            IsStopping = false;
            _source.Stop();
            _source.clip = clip;
            SetShape(shape);
            _source.Play();
        }

        public void SetShape(SfxShape shape)
        {
            _source.volume = _baseVolume * shape.VolumeScale;
            _source.pitch = _basePitch * shape.PitchScale;
        }

        public void FadeOutAndStop(float fadeSeconds)
        {
            // 게임을 끌 때는 AudioManager가 먼저 사라져 있을 수 있다.
            if (_source == null)
            {
                return;
            }

            IsStopping = true;
            _stopFadeSeconds = fadeSeconds;
            _stopFadeElapsed = 0f;
            _stopFadeStartVolume = _source.volume;
        }

        public void AdvanceStopFade(float deltaSeconds)
        {
            if (!IsStopping)
            {
                return;
            }

            _stopFadeElapsed += deltaSeconds;
            if (_stopFadeElapsed < _stopFadeSeconds)
            {
                _source.volume = _stopFadeStartVolume * (1f - (_stopFadeElapsed / _stopFadeSeconds));
                return;
            }

            _source.Stop();
            IsStopping = false;
            IsSounding = false;
        }
    }
}
