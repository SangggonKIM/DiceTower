using Game.Common;
using Game.Core;
using Game.Ingame;
using Game.Outgame.Record;
using UnityEngine;

namespace Game.UI
{
    // 무한 모드에서 기록 목표를 넘기면 점수·PAYOUT 연출이 끝나 IDLE이 된 뒤 NEW RECORD 배너와 폭죽을 띄운다.
    public sealed class RecordGoalCelebrationView : ViewBase
    {
        private const string BannerPrefix = "NEW RECORD ";
        private const string BannerSuffix = "!";
        private const double NoPendingGoal = 0;

        [SerializeField] private Color _bannerColor = new Color(0f, 0.94f, 1f);

        private RecordGoalManager _recordGoalManager;
        private IRollFlowEvents _rollEvents;
        private ICelebration _celebration;
        private double _pendingGoal = NoPendingGoal;

        public void Construct(RecordGoalManager recordGoalManager, IRollFlowEvents rollEvents, ICelebration celebration)
        {
            _recordGoalManager = recordGoalManager;
            _rollEvents = rollEvents;
            _celebration = celebration;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _recordGoalManager.OnRecordGoalReached += HoldCelebrationUntilIdle;
            _rollEvents.OnPhaseChanged += CelebratePendingGoal;
        }

        protected override void Unsubscribe()
        {
            _recordGoalManager.OnRecordGoalReached -= HoldCelebrationUntilIdle;
            _rollEvents.OnPhaseChanged -= CelebratePendingGoal;
        }

        private void HoldCelebrationUntilIdle(double reachedGoal)
        {
            _pendingGoal = reachedGoal;
            CelebratePendingGoal(_rollEvents.Phase);
        }

        private void CelebratePendingGoal(RollPhase phase)
        {
            if (_pendingGoal <= NoPendingGoal || phase != RollPhase.Idle)
            {
                return;
            }

            string goalText = NumberFormatter.Format(_pendingGoal);
            _pendingGoal = NoPendingGoal;
            _celebration.Celebrate(BannerPrefix + goalText + BannerSuffix, _bannerColor);
        }
    }
}
