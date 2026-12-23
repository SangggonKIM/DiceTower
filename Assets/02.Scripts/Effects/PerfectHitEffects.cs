using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    public sealed class PerfectHitEffects : MonoBehaviour, IPerfectHit
    {
        [SerializeField] private SfxData _hitSfx;
        [SerializeField, Min(0f)] private float _hitstopSeconds = 0.06f;
        [SerializeField, Min(0f)] private float _shakeStrength = 0.14f;
        [SerializeField, Min(0f)] private float _shakeSeconds = 0.15f;
        [SerializeField] private Color _flashColor = Color.white;
        [SerializeField, Range(0f, 1f)] private float _flashAlpha = 0.7f;
        [SerializeField, Range(1, 4)] private int _flashFrames = 2;

        private ISfxPlayer _sfxPlayer;
        private IBgmDucker _bgmDucker;
        private IGameFeel _gameFeel;

        public void Construct(ISfxPlayer sfxPlayer, IBgmDucker bgmDucker, IGameFeel gameFeel)
        {
            _sfxPlayer = sfxPlayer;
            _bgmDucker = bgmDucker;
            _gameFeel = gameFeel;
        }

        public void PlayPerfectHit()
        {
            _sfxPlayer.PlaySfx(_hitSfx);
            _bgmDucker.DuckBgm();
            _gameFeel.Hitstop(_hitstopSeconds);
            _gameFeel.ShakeScreenFor(_shakeStrength, _shakeSeconds);
            _gameFeel.BlinkScreen(_flashColor, _flashAlpha, _flashFrames);
        }
    }
}
