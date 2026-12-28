using System;
using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 폭죽이 터지는 순간의 그림과 화면 충격(흔들림, 줌, 번쩍임, 히트스톱)을 크기별로 낸다.
    public sealed class FireworkBurstSpawner : MonoBehaviour
    {
        [SerializeField] private FireworkBurstView _burstPrefab;
        [SerializeField] private Transform _burstRoot;
        [SerializeField] private FireworkPalette _corePalette;
        [SerializeField] private FireworkTier[] _tiers;
        [SerializeField, Range(0f, 1f)] private float _whiteBlinkAlpha = 0.85f;

        private ComponentPool<FireworkBurstView> _burstPool;
        private IGameFeel _gameFeel;
        private ICameraKick _cameraKick;

        public void Construct(IGameFeel gameFeel, ICameraKick cameraKick)
        {
            _gameFeel = gameFeel;
            _cameraKick = cameraKick;
        }

        public FireworkTier GetTier(FireworkSize size)
        {
            return Array.Find(_tiers, tier => tier.Size == size);
        }

        public void ShowBurst(Vector2 position, Color color, FireworkTier tier)
        {
            _burstPool ??= new ComponentPool<FireworkBurstView>(_burstPrefab, _burstRoot);
            _burstPool.Rent().Play(tier.PickStyle(), position, color, _corePalette.PickRandom(), _burstPool.Return);
            HitScreen(color, tier);
        }

        private void HitScreen(Color color, FireworkTier tier)
        {
            _gameFeel.AddScreenShake(tier.ScreenShake);
            _cameraKick.Kick(tier.ZoomKick, tier.PickRollDegrees());
            if (tier.FlashAlpha > 0f)
            {
                _gameFeel.FlashScreen(color, tier.FlashAlpha);
            }

            if (tier.WhiteBlinkFrames > 0)
            {
                _gameFeel.BlinkScreen(Color.white, _whiteBlinkAlpha, tier.WhiteBlinkFrames);
            }

            if (tier.HitstopSeconds > 0f)
            {
                _gameFeel.Hitstop(tier.HitstopSeconds);
            }
        }
    }
}
