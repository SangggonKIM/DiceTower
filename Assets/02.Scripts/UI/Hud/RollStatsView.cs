using Game.Common;
using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 3절 6번 아래 통계: 굴림 수, 누적 획득, 최고 굴림, 클리어 목표.
    public sealed class RollStatsView : ViewBase
    {
        [SerializeField] private TMP_Text _statsText;

        private GameState _state;
        private RollService _rollService;
        private double _clearGold;

        public void Construct(GameState state, RollService rollService, double clearGold)
        {
            _state = state;
            _rollService = rollService;
            _clearGold = clearGold;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollService.OnRollCompleted += RenderStats;
            RenderStats(null);
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollCompleted -= RenderStats;
        }

        private void RenderStats(RollResult result)
        {
            _statsText.text = "ROLLS " + _state.RollCount + " / EARNED " + NumberFormatter.Format(_state.TotalEarnedGold) + "G\n"
                + "BEST ROLL " + NumberFormatter.Format(_state.BestRollGold) + "G\n"
                + "GOAL: ONE ROLL " + NumberFormatter.Format(_clearGold) + "G";
        }
    }
}
