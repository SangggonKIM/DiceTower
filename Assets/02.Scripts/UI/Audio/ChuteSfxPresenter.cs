using Game.Common;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 덮개가 열리고 주사위가 슈트를 굴러 통에 떨어지기까지의 소리.
    public sealed class ChuteSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _hatchSfx;
        [SerializeField] private SfxData _chuteRollSfx;
        [SerializeField] private SfxData _genesisRainSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private ISfxPlayer _sfxPlayer;
        private IDiceTubEntrance _entrance;

        public void Construct(ISfxPlayer sfxPlayer, IDiceTubEntrance entrance)
        {
            _sfxPlayer = sfxPlayer;
            _entrance = entrance;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _entrance.OnEntranceOpenChanged += PlayHatch;
            _entrance.OnRideStarted += PlayChuteRoll;
            _entrance.OnFreeDiceLanded += PlayGenesisRain;
        }

        protected override void Unsubscribe()
        {
            _entrance.OnEntranceOpenChanged -= PlayHatch;
            _entrance.OnRideStarted -= PlayChuteRoll;
            _entrance.OnFreeDiceLanded -= PlayGenesisRain;
            _sfxPlayer.StopSfx(_genesisRainSfx);
        }

        private void PlayHatch(bool isOpen)
        {
            if (isOpen)
            {
                _sfxPlayer.PlaySfxFromHit(_hatchSfx);
            }
        }

        // 공짜 주사위는 쏟아지는 소리(sfx_genesis_rain)가 구르는 소리까지 대신한다.
        private void PlayChuteRoll(DiceArrival arrival)
        {
            if (arrival == DiceArrival.Purchase)
            {
                _sfxPlayer.PlaySfxFromHit(_chuteRollSfx);
            }
        }

        private void PlayGenesisRain(bool hasSecondWave)
        {
            float hitSeconds = SfxData.HitSecondsOf(_genesisRainSfx);
            _sfxPlayer.PlaySfx(_genesisRainSfx, SfxShape.Original, hasSecondWave ? SfxSpan.From(hitSeconds) : _syncTimings.GenesisRain.SingleWaveSpanFrom(hitSeconds));
        }
    }
}
