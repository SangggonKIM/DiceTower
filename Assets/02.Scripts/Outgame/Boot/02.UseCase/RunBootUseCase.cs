using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Game.Network;

namespace Game.Outgame.Boot
{
    public sealed class RunBootUseCase
    {
        private readonly BootFlowManager _bootFlow;
        private readonly Dictionary<BootStep, IBootStep> _stepsByKind = new Dictionary<BootStep, IBootStep>();

        private bool _isRunning;

        public RunBootUseCase(BootFlowManager bootFlow, IEnumerable<IBootStep> bootSteps)
        {
            _bootFlow = bootFlow;
            foreach (IBootStep bootStep in bootSteps)
            {
                _stepsByKind.Add(bootStep.Step, bootStep);
            }

            foreach (BootStep requiredStep in new[] { BootStep.Login, BootStep.LoadTables, BootStep.LoadUserData })
            {
                if (!_stepsByKind.ContainsKey(requiredStep))
                {
                    throw new ArgumentException($"부팅 단계 {requiredStep}의 구현이 없다.", nameof(bootSteps));
                }
            }
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            if (_isRunning || _bootFlow.IsCompleted)
            {
                return;
            }

            _isRunning = true;
            try
            {
                if (_bootFlow.IsFailed)
                {
                    _bootFlow.RetryCurrentStep();
                }
                else if (_bootFlow.CurrentStep == BootStep.Boot)
                {
                    _bootFlow.CompleteCurrentStep();
                }

                while (!_bootFlow.IsCompleted)
                {
                    ApiResult result = await _stepsByKind[_bootFlow.CurrentStep].RunAsync(cancellationToken);
                    if (!result.IsSuccess)
                    {
                        _bootFlow.FailCurrentStep(result);
                        return;
                    }

                    _bootFlow.CompleteCurrentStep();
                }
            }
            finally
            {
                _isRunning = false;
            }
        }
    }
}
