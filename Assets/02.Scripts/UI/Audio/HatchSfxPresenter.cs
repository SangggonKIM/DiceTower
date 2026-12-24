using Game.Common;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 골드 패널 밑 덮개가 열리고 주사위가 통으로 떨어지기까지의 소리.
    public sealed class HatchSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _hatchSfx;
        [SerializeField] private SfxData _dropSfx;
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
            _entrance.OnDropStarted += PlayDrop;
            _entrance.OnFreeDiceLanded += PlayGenesisRain;
        }

        protected override void Unsubscribe()
        {
            _entrance.OnEntranceOpenChanged -= PlayHatch;
            _entrance.OnDropStarted -= PlayDrop;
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

        // 공짜 주사위는 쏟아지는 소리(sfx_genesis_rain)가 떨어지는 소리까지 대신한다.
        private void PlayDrop(DiceArrival arrival)
        {
            if (arrival == DiceArrival.Purchase)
            {
                _sfxPlayer.PlaySfxFromHit(_dropSfx);
            }
        }

        private void PlayGenesisRain(bool hasSecondWave)
        {
            float hitSeconds = SfxData.HitSecondsOf(_genesisRainSfx);
            _sfxPlayer.PlaySfx(_genesisRainSfx, SfxShape.Original, hasSecondWave ? SfxSpan.From(hitSeconds) : _syncTimings.GenesisRain.SingleWaveSpanFrom(hitSeconds));
        }
    }
}
