using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 19-4절 상자 개봉: 히트스톱 → 금색 빛기둥 + 큰 파티클 + 흔들림 + GIFT! 글자. 받은 아이템은 정산 뒤 획득 카드에서 보인다.
    public sealed class GiftBoxOpenEffects : ViewBase
    {
        private const string GiftLabel = "GIFT!";
        private const float TextHeightAboveDieFactor = 1.2f;
        private const float HalfSizeFactor = 0.5f;

        [SerializeField] private Color _giftColor = new Color(1f, 0.85f, 0.2f, 1f);
        [SerializeField] private float _hitstopSeconds = 0.12f;
        [SerializeField] private float _screenShake = 0.12f;
        [SerializeField] private float _beamWidthPerDieSize = 1.8f;
        [SerializeField] private float _beamHeight = 4f;
        [SerializeField] private FeelBurst _burst = new FeelBurst(false, new Color(1f, 0.85f, 0.2f), 24, 2.2f);
        [SerializeField] private FeelBurst _confettiBurst = new FeelBurst(false, new Color(1f, 0.17f, 0.84f), 14, 1.6f);

        private IGiftBoxEvents _giftBoxes;
        private IDiceTubPoses _poses;
        private IGameFeel _gameFeel;
        private IBeamSpawner _beamSpawner;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IFloatingTextSpawner _floatingTextSpawner;

        public void Construct(
            IGiftBoxEvents giftBoxes,
            IDiceTubPoses poses,
            IGameFeel gameFeel,
            IBeamSpawner beamSpawner,
            IParticleBurstSpawner particleBurstSpawner,
            IFloatingTextSpawner floatingTextSpawner)
        {
            _giftBoxes = giftBoxes;
            _poses = poses;
            _gameFeel = gameFeel;
            _beamSpawner = beamSpawner;
            _particleBurstSpawner = particleBurstSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _giftBoxes.OnGiftOpened += PlayGiftOpen;
        }

        protected override void Unsubscribe()
        {
            _giftBoxes.OnGiftOpened -= PlayGiftOpen;
        }

        private void PlayGiftOpen(int dieIndex)
        {
            DiePose pose = _poses.GetDiePose(dieIndex);
            _gameFeel.Hitstop(_hitstopSeconds);
            _gameFeel.AddScreenShake(_screenShake);
            Vector2 bottom = pose.Position + (Vector2.down * pose.Size * HalfSizeFactor);
            _beamSpawner.ShowBeam(bottom, pose.Size * _beamWidthPerDieSize, _beamHeight, _giftColor);
            _burst.Emit(_particleBurstSpawner, pose.Position, _giftColor);
            _confettiBurst.Emit(_particleBurstSpawner, pose.Position, _giftColor);
            _floatingTextSpawner.ShowText(GiftLabel, _giftColor, pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor));
        }
    }
}
