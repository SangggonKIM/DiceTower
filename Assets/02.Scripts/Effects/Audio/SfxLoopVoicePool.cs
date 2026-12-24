using Game.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Effects
{
    // 이어지는 효과음 전용 자리. 짧은 효과음(SfxVoicePool)과 자리를 나눠 써서, 소리가 몰려도 루프가 밀려 끊기지 않는다.
    public sealed class SfxLoopVoicePool
    {
        private const int NoVoice = -1;

        private readonly SfxLoopVoice[] _voices;
        private readonly long[] _startOrders;
        private long _startCount;

        public SfxLoopVoicePool(Transform parent, AudioMixerGroup output, int voiceCount)
        {
            _voices = new SfxLoopVoice[voiceCount];
            _startOrders = new long[voiceCount];
            for (int voice = 0; voice < voiceCount; voice++)
            {
                _voices[voice] = new SfxLoopVoice(parent, output, voice);
            }
        }

        public SfxLoopHandle Start(SfxData sfx, AudioClip clip, SfxShape shape)
        {
            int voice = FindFreeOrStoppingVoice();
            if (voice == NoVoice)
            {
                Debug.LogWarning($"이어지는 효과음 자리 {_voices.Length}개가 모두 차서 {sfx.name}을 재생하지 않았습니다.", sfx);
                return SfxLoopHandle.None;
            }

            _voices[voice].Start(sfx, clip, shape);
            _startOrders[voice] = ++_startCount;
            return new SfxLoopHandle(voice, _startCount);
        }

        public void SetShape(SfxLoopHandle loop, SfxShape shape)
        {
            if (IsAlive(loop))
            {
                _voices[loop.Voice].SetShape(shape);
            }
        }

        public void Stop(SfxLoopHandle loop, float fadeSeconds)
        {
            if (IsAlive(loop))
            {
                _voices[loop.Voice].FadeOutAndStop(fadeSeconds);
            }
        }

        public void AdvanceFades(float deltaSeconds)
        {
            foreach (SfxLoopVoice voice in _voices)
            {
                voice.AdvanceStopFade(deltaSeconds);
            }
        }

        private bool IsAlive(SfxLoopHandle loop)
        {
            return loop.StartOrder != SfxLoopHandle.None.StartOrder
                && _startOrders[loop.Voice] == loop.StartOrder
                && _voices[loop.Voice].IsSounding
                && !_voices[loop.Voice].IsStopping;
        }

        private int FindFreeOrStoppingVoice()
        {
            int stoppingVoice = NoVoice;
            for (int voice = 0; voice < _voices.Length; voice++)
            {
                if (!_voices[voice].IsSounding)
                {
                    return voice;
                }

                if (_voices[voice].IsStopping)
                {
                    stoppingVoice = voice;
                }
            }

            return stoppingVoice;
        }
    }
}
