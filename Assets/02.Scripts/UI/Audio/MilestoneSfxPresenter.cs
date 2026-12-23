using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 보유 주사위가 다음 마일스톤 개수에 닿는 순간 낸다. 한 번에 여러 개를 넘겨도 한 번만 낸다.
    public sealed class MilestoneSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _milestoneSfx;

        private ISfxPlayer _sfxPlayer;
        private GameState _state;
        private MilestoneSettings _milestone;
        private int _nextMilestoneDiceCount;

        public void Construct(ISfxPlayer sfxPlayer, GameState state, MilestoneSettings milestone)
        {
            _sfxPlayer = sfxPlayer;
            _state = state;
            _milestone = milestone;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _nextMilestoneDiceCount = EconomyCalculator.CalculateNextMilestoneDiceCount(_state.TotalDiceCount, _milestone);
            _state.OnDiceCountChanged += PlayWhenMilestoneReached;
        }

        protected override void Unsubscribe()
        {
            _state.OnDiceCountChanged -= PlayWhenMilestoneReached;
        }

        private void PlayWhenMilestoneReached(int totalDiceCount)
        {
            if (totalDiceCount >= _nextMilestoneDiceCount)
            {
                _sfxPlayer.PlaySfx(_milestoneSfx);
            }

            _nextMilestoneDiceCount = EconomyCalculator.CalculateNextMilestoneDiceCount(totalDiceCount, _milestone);
        }
    }
}
