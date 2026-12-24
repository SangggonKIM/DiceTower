using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 마일스톤 벨트의 연출 순서대로 소리를 낸다: 이전 보상이 연기로 사라짐 → 빛이 날아감 → 상자가 덜컹 → 벨트 → 상자 열림 → 코인 착지.
    public sealed class MilestoneSfxPresenter : ViewBase
    {
        private const float BeltFadeSeconds = 0.12f;

        [SerializeField] private SfxData _vanishSfx;
        [SerializeField] private SfxData _energySfx;
        [SerializeField] private SfxData _chargeSfx;
        [SerializeField] private SfxData _beltSfx;
        [Tooltip("걸쇠 소리부터 들리고, 타격이 뚜껑이 들리는 순간과 맞는다.")]
        [SerializeField] private SfxData _openSfx;
        [Tooltip("상자가 열리는 순간 함께 울리는 마일스톤 팡파르.")]
        [SerializeField] private SfxData _milestoneSfx;
        [SerializeField] private SfxData _coinLandSfx;

        private ISfxPlayer _sfxPlayer;
        private MilestoneBeltView _belt;

        public void Construct(ISfxPlayer sfxPlayer, MilestoneBeltView belt)
        {
            _sfxPlayer = sfxPlayer;
            _belt = belt;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _belt.OnRewardVanished += PlayVanish;
            _belt.OnEnergyLaunched += PlayEnergy;
            _belt.OnChestCharged += PlayCharge;
            _belt.OnBeltStarted += PlayBelt;
            _belt.OnChestUnlatched += PlayOpen;
            _belt.OnChestOpened += PlayMilestone;
            _belt.OnCoinLanded += PlayCoinLand;
        }

        protected override void Unsubscribe()
        {
            _belt.OnRewardVanished -= PlayVanish;
            _belt.OnEnergyLaunched -= PlayEnergy;
            _belt.OnChestCharged -= PlayCharge;
            _belt.OnBeltStarted -= PlayBelt;
            _belt.OnChestUnlatched -= PlayOpen;
            _belt.OnChestOpened -= PlayMilestone;
            _belt.OnCoinLanded -= PlayCoinLand;
        }

        private void PlayVanish()
        {
            _sfxPlayer.PlaySfxFromHit(_vanishSfx);
        }

        private void PlayEnergy()
        {
            _sfxPlayer.PlaySfxFromHit(_energySfx);
        }

        private void PlayCharge()
        {
            _sfxPlayer.PlaySfxFromHit(_chargeSfx);
        }

        private void PlayBelt()
        {
            float rideSeconds = _belt.RideSeconds;
            _sfxPlayer.PlaySfx(_beltSfx, SfxShape.Original, new SfxSpan(0f, rideSeconds - BeltFadeSeconds, rideSeconds));
        }

        private void PlayOpen()
        {
            _sfxPlayer.PlaySfx(_openSfx);
        }

        private void PlayMilestone()
        {
            _sfxPlayer.PlaySfxFromHit(_milestoneSfx);
        }

        private void PlayCoinLand()
        {
            _sfxPlayer.PlaySfxFromHit(_coinLandSfx);
        }
    }
}
