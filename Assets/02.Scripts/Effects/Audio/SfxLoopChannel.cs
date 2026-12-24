using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 한 번에 하나만 이어지는 소리(ISfxLoopPlayer). 새 소리를 틀면 앞의 소리는 줄어들며 멈춘다.
    public sealed class SfxLoopChannel
    {
        // 파형 중간에서 뚝 끊으면 "틱" 잡음이 나므로 아주 짧게 줄인다.
        private const float StopFadeSeconds = 0.06f;

        private readonly SfxLoopVoicePool _loopVoices;
        private SfxData _playingSfx;
        private SfxLoopHandle _loop;

        public SfxLoopChannel(SfxLoopVoicePool loopVoices)
        {
            _loopVoices = loopVoices;
        }

        public void Play(SfxData sfx, AudioClip clip)
        {
            if (_playingSfx == sfx)
            {
                return;
            }

            Stop();
            _playingSfx = sfx;
            _loop = _loopVoices.Start(sfx, clip, SfxShape.Original);
        }

        public void SetShape(SfxShape shape)
        {
            _loopVoices.SetShape(_loop, shape);
        }

        public void Stop()
        {
            _playingSfx = null;
            _loopVoices.Stop(_loop, StopFadeSeconds);
        }
    }
}
