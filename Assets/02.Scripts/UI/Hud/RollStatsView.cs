using System.Globalization;
using Game.Common;
using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 설정 창의 통계: 굴림 수, 누적 획득. 최고 굴림과 목표는 JackpotBoardView가 보여 준다.
    public sealed class RollStatsView : ViewBase
    {
        [SerializeField] private TMP_Text _rollCountText;
        [SerializeField] private TMP_Text _earnedGoldText;

        private GameState _state;
        private RollService _rollService;

        public void Construct(GameState state, RollService rollService)
        {
            _state = state;
            _rollService = rollService;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollService.OnRollCompleted += RenderStatsAfterRoll;
            RenderStats();
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollCompleted -= RenderStatsAfterRoll;
        }

        private void RenderStatsAfterRoll(RollResult result)
        {
            RenderStats();
        }

        private void RenderStats()
        {
            _rollCountText.text = _state.RollCount.ToString(CultureInfo.InvariantCulture);
            _earnedGoldText.text = NumberFormatter.Format(_state.TotalEarnedGold) + " G";
        }
    }
}
