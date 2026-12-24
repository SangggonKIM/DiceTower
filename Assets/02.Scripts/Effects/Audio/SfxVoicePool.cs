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
        // 파형 중간에서 뚝 끊으면 "틱" 잡음이 나므로 아주 짧게 줄인다.
        private const float StopFadeSeconds = 0.03f;
        // 재생 위치를 클립 끝으로 두면 오류가 나므로 끝보다 조금 앞까지만 건너뛴다.
        private const float LatestStartRatio = 0.99f;

        private readonly AudioSource[] _sources;
        private readonly SfxData[] _playingSfx;
        private readonly long[] _playOrder;
        private readonly float[] _fullVolumes;
        private readonly SfxSpan[] _spans;
        private readonly bool[] _isStopping;
        private readonly Dictionary<SfxData, float> _lastPlayTimes = new Dictionary<SfxData, float>();
        private long _playCount;

        public SfxVoicePool(Transform parent, AudioMixerGroup output, int voiceCount)
        {
            _sources = new AudioSource[voiceCount];
            _playingSfx = new SfxData[voiceCount];
            _playOrder = new long[voiceCount];
            _fullVolumes = new float[voiceCount];
            _spans = new SfxSpan[voiceCount];
            _isStopping = new bool[voiceCount];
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

        public void Play(SfxData sfx, AudioClip clip, SfxShape shape, SfxSpan span)
        {
            if (IsTooSoon(sfx))
            {
                return;
            }

            bool isOverSfxLimit = sfx.UseVoiceLimit && CountPlayingVoicesOf(sfx) >= sfx.MaxVoices;
            int voice = isOverSfxLimit ? FindOldestVoice(sfx) : FindFreeOrOldestVoice();
            if (isOverSfxLimit && HeardSecondsOf(voice) < sfx.MinHeardSeconds)
            {
                return;
            }

            _lastPlayTimes[sfx] = Time.unscaledTime;
            AudioSource source = _sources[voice];
            source.Stop();
            source.clip = clip;
            source.volume = Mathf.Clamp01(sfx.PickVolume() * shape.VolumeScale);
            source.pitch = sfx.PickPitch(shape.IsPitchExact) * shape.PitchScale;
            source.time = Mathf.Min(span.StartSeconds, clip.length * LatestStartRatio);
            source.Play();
            EndEarly(source, span);
            _fullVolumes[voice] = source.volume;
            _spans[voice] = span;
            _isStopping[voice] = false;
            _playingSfx[voice] = sfx;
            _playOrder[voice] = ++_playCount;
        }

        public void Stop(SfxData sfx)
        {
            Stop(sfx, StopFadeSeconds);
        }

        // 게임을 끌 때는 AudioManager가 먼저 사라진 뒤에 불릴 수 있다.
        public void Stop(SfxData sfx, float fadeSeconds)
        {
            for (int voice = 0; voice < _sources.Length; voice++)
            {
                if (_sources[voice] != null && IsSounding(voice, sfx))
                {
                    float playedSeconds = _sources[voice].time;
                    _fullVolumes[voice] = _sources[voice].volume;
                    _spans[voice] = new SfxSpan(0f, playedSeconds, playedSeconds + (fadeSeconds * _sources[voice].pitch));
                    _isStopping[voice] = true;
                }
            }
        }

        public void AdvanceFades()
        {
            for (int voice = 0; voice < _sources.Length; voice++)
            {
                AudioSource source = _sources[voice];
                if (!_spans[voice].IsEndingEarly || !source.isPlaying)
                {
                    continue;
                }

                float fadedRatio = Mathf.InverseLerp(_spans[voice].FadeStartSeconds, _spans[voice].EndSeconds, source.time);
                source.volume = _fullVolumes[voice] * (1f - fadedRatio);
                if (fadedRatio >= 1f)
                {
                    source.Stop();
                }
            }
        }

        // 프레임이 늦어도 EndSeconds 뒤의 소리가 새지 않게 오디오 시계로도 끝을 정해 둔다.
        private static void EndEarly(AudioSource source, SfxSpan span)
        {
            if (span.IsEndingEarly)
            {
                source.SetScheduledEndTime(AudioSettings.dspTime + ((span.EndSeconds - span.StartSeconds) / source.pitch));
            }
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

        private float HeardSecondsOf(int voice)
        {
            return (_sources[voice].time - _spans[voice].StartSeconds) / _sources[voice].pitch;
        }

        // 줄어들며 꺼지는 중인 소리는 이미 끝난 것으로 본다. 그 사이에 다시 낸 소리가 재생 제한에 걸려 사라지지 않는다.
        private bool IsSounding(int voice, SfxData sfx)
        {
            return _sources[voice].isPlaying && _playingSfx[voice] == sfx && !_isStopping[voice];
        }

        private int CountPlayingVoicesOf(SfxData sfx)
        {
            int playingCount = 0;
            for (int voice = 0; voice < _sources.Length; voice++)
            {
                if (IsSounding(voice, sfx))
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
                bool isCandidate = sfx == null ? _sources[voice].isPlaying : IsSounding(voice, sfx);
                if (isCandidate && (oldestVoice == NoVoice || _playOrder[voice] < _playOrder[oldestVoice]))
                {
                    oldestVoice = voice;
                }
            }

            return oldestVoice == NoVoice ? 0 : oldestVoice;
        }
    }
}
