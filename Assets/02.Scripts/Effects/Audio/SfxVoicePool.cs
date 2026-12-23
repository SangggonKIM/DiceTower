using System.Collections.Generic;
using Game.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Effects
{
    // 효과음용 AudioSource를 미리 만들어 돌려 쓴다. 소리마다 피치·볼륨이 달라서 한 소스에 PlayOneShot을 겹치지 않는다.
    // 자리가 없으면 가장 오래된 소리를 끊는다(사운드별 제한에 걸리면 같은 사운드 중 가장 오래된 것).
    public sealed class SfxVoicePool
    {
        private const int NoVoice = -1;

        private readonly AudioSource[] _sources;
        private readonly SfxData[] _playingSfx;
        private readonly long[] _playOrder;
        private readonly Dictionary<SfxData, float> _lastPlayTimes = new Dictionary<SfxData, float>();
        private long _playCount;

        public SfxVoicePool(Transform parent, AudioMixerGroup output, int voiceCount)
        {
            _sources = new AudioSource[voiceCount];
            _playingSfx = new SfxData[voiceCount];
            _playOrder = new long[voiceCount];
            for (int voice = 0; voice < voiceCount; voice++)
            {
                _sources[voice] = CreateSource(parent, output, voice);
            }
        }

        public int CountPlayingVoices()
        {
            int playingCount = 0;
            foreach (AudioSource source in _sources)
            {
                if (source.isPlaying)
                {
                    playingCount++;
                }
            }

            return playingCount;
        }

        public void Play(SfxData sfx, AudioClip clip, SfxShape shape)
        {
            if (IsTooSoon(sfx))
            {
                return;
            }

            _lastPlayTimes[sfx] = Time.unscaledTime;
            bool isOverSfxLimit = sfx.UseVoiceLimit && CountPlayingVoicesOf(sfx) >= sfx.MaxVoices;
            int voice = isOverSfxLimit ? FindOldestVoice(sfx) : FindFreeOrOldestVoice();
            AudioSource source = _sources[voice];
            source.Stop();
            source.clip = clip;
            source.volume = sfx.PickVolume() * shape.VolumeScale;
            source.pitch = sfx.PickPitch() * shape.PitchScale;
            source.Play();
            _playingSfx[voice] = sfx;
            _playOrder[voice] = ++_playCount;
        }

        private static AudioSource CreateSource(Transform parent, AudioMixerGroup output, int voice)
        {
            var voiceObject = new GameObject("SfxVoice" + voice);
            voiceObject.transform.SetParent(parent, false);
            var source = voiceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = output;
            return source;
        }

        private bool IsTooSoon(SfxData sfx)
        {
            return _lastPlayTimes.TryGetValue(sfx, out float lastPlayTime)
                && Time.unscaledTime - lastPlayTime < sfx.MinIntervalSeconds;
        }

        private int CountPlayingVoicesOf(SfxData sfx)
        {
            int playingCount = 0;
            for (int voice = 0; voice < _sources.Length; voice++)
            {
                if (_sources[voice].isPlaying && _playingSfx[voice] == sfx)
                {
                    playingCount++;
                }
            }

            return playingCount;
        }

        private int FindFreeOrOldestVoice()
        {
            for (int voice = 0; voice < _sources.Length; voice++)
            {
                if (!_sources[voice].isPlaying)
                {
                    return voice;
                }
            }

            return FindOldestVoice(null);
        }

        // sfx가 null이면 모든 소리 중에서 찾는다.
        private int FindOldestVoice(SfxData sfx)
        {
            int oldestVoice = NoVoice;
            for (int voice = 0; voice < _sources.Length; voice++)
            {
                bool isCandidate = _sources[voice].isPlaying && (sfx == null || _playingSfx[voice] == sfx);
                if (isCandidate && (oldestVoice == NoVoice || _playOrder[voice] < _playOrder[oldestVoice]))
                {
                    oldestVoice = voice;
                }
            }

            return oldestVoice == NoVoice ? 0 : oldestVoice;
        }
    }
}
