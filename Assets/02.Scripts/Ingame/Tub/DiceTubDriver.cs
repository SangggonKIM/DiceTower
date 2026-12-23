using System.Collections.Generic;
using UnityEngine;

namespace Game.Ingame
{
    public sealed class DiceTubDriver : MonoBehaviour
    {
        private IReadOnlyList<IRollTicker> _rollTickers;
        private IDiceTubSimulation _simulation;

        // 굴림 흐름을 먼저, 그 흐름을 쓰는 쪽(자동 굴림 등)을 뒤에 넘긴다. 이 순서대로 Tick한다.
        public void Construct(IReadOnlyList<IRollTicker> rollTickers, IDiceTubSimulation simulation)
        {
            _rollTickers = rollTickers;
            _simulation = simulation;
        }

        private void Update()
        {
            if (_rollTickers == null)
            {
                return;
            }

            float gameDeltaTime = Time.deltaTime;
            float realDeltaTime = Time.unscaledDeltaTime;
            foreach (IRollTicker rollTicker in _rollTickers)
            {
                rollTicker.Tick(gameDeltaTime, realDeltaTime);
            }

            _simulation.Step(gameDeltaTime, realDeltaTime);
        }

        private void OnDestroy()
        {
            if (_rollTickers != null)
            {
                foreach (IRollTicker rollTicker in _rollTickers)
                {
                    rollTicker.Dispose();
                }
            }

            _simulation?.Dispose();
        }
    }
}
