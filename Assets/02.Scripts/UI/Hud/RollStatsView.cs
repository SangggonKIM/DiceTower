using Game.Common;
using Game.Core;
using Game.Outgame.Record;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 3절 6번 아래 통계: 굴림 수, 누적 획득, 최고 굴림, 목표(클리어 전에는 클리어 금액, 뒤에는 다음 기록 목표).
    public sealed class RollStatsView : ViewBase
    {
        private const string ClearGoalPrefix = "GOAL: ONE ROLL ";
        private const string RecordGoalPrefix = "NEXT GOAL: ONE ROLL ";

        [SerializeField] private TMP_Text _statsText;

        private GameState _state;
        private RollService _rollService;
        private RecordGoalManager _recordGoalManager;

        public void Construct(GameState state, RollService rollService, RecordGoalManager recordGoalManager)
        {
            _state = state;
            _rollService = rollService;
            _recordGoalManager = recordGoalManager;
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
            string goalPrefix = _recordGoalManager.IsCleared ? RecordGoalPrefix : ClearGoalPrefix;
            _statsText.text = "ROLLS " + _state.RollCount + " / EARNED " + NumberFormatter.Format(_state.TotalEarnedGold) + "G\n"
                + "BEST ROLL " + NumberFormatter.Format(_state.BestRollGold) + "G\n"
                + goalPrefix + NumberFormatter.Format(_recordGoalManager.NextGoal) + "G";
        }
    }
}
