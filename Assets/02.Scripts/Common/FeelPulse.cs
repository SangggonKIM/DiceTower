using System;
using UnityEngine;

namespace Game.Common
{
    // 한 순간의 게임필 묶음(흔들림·플래시·히트스톱·파티클). 희귀도 공개, 게이지 등급, 잭팟이 같은 모양으로 쓴다.
    [Serializable]
    public sealed class FeelPulse
    {
        [SerializeField] private float _screenShake;
        [SerializeField] private float _flashAlpha;
        [SerializeField] private bool _flashUsesSourceColor = true;
        [SerializeField] private Color _flashColor = Color.white;
        [SerializeField] private float _hitstopSeconds;
        [SerializeField] private FeelBurst[] _bursts = Array.Empty<FeelBurst>();

        public FeelPulse(float screenShake, float flashAlpha, bool flashUsesSourceColor, float hitstopSeconds, params FeelBurst[] bursts)
        {
            _screenShake = screenShake;
            _flashAlpha = flashAlpha;
            _flashUsesSourceColor = flashUsesSourceColor;
            _hitstopSeconds = hitstopSeconds;
            _bursts = bursts;
        }

        public void Play(IGameFeel gameFeel, IParticleBurstSpawner particleBurstSpawner, Vector2 worldPosition, Color sourceColor)
        {
            if (_screenShake > 0f)
            {
                gameFeel.AddScreenShake(_screenShake);
            }

            if (_flashAlpha > 0f)
            {
                gameFeel.FlashScreen(_flashUsesSourceColor ? sourceColor : _flashColor, _flashAlpha);
            }

            if (_hitstopSeconds > 0f)
            {
                gameFeel.Hitstop(_hitstopSeconds);
            }

            foreach (FeelBurst burst in _bursts)
            {
                burst.Emit(particleBurstSpawner, worldPosition, sourceColor);
            }
        }
    }
}
