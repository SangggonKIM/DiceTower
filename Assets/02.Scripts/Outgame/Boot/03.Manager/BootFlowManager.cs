using System;
using Game.Network;

namespace Game.Outgame.Boot
{
    public sealed class BootFlowManager
    {
        private static readonly BootStep[] StepOrder =
        {
            BootStep.Boot,
            BootStep.Login,
            BootStep.LoadTables,
            BootStep.LoadUserData,
            BootStep.Main,
        };

        private int _currentStepIndex;

        public event Action<BootStep> OnStepEntered;

        public event Action<BootStep, ApiResult> OnStepFailed;

        public BootStep CurrentStep
        {
            get { return StepOrder[_currentStepIndex]; }
        }

        public bool IsCompleted
        {
            get { return CurrentStep == BootStep.Main; }
        }

        public bool IsFailed { get; private set; }

        public void CompleteCurrentStep()
        {
            if (IsCompleted)
            {
                throw new InvalidOperationException("부팅이 이미 끝났다.");
            }

            IsFailed = false;
            _currentStepIndex++;
            OnStepEntered?.Invoke(CurrentStep);
        }

        public void FailCurrentStep(ApiResult failure)
        {
            IsFailed = true;
            OnStepFailed?.Invoke(CurrentStep, failure);
        }

        public void RetryCurrentStep()
        {
            IsFailed = false;
            OnStepEntered?.Invoke(CurrentStep);
        }
    }
}
