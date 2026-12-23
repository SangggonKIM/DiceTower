using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Ingame
{
    // 기획서 16절 디버그 키. G = 골드 10배(최소 +1000), D = 공짜 주사위 10개, P = 성능 로그 켜기/끄기. 에디터와 Development Build에서만 동작한다.
    public sealed class DebugCheatInput : MonoBehaviour
    {
        private const int FreeDiceCount = 10;
        private const double CheatGoldMultiplier = 10;
        private const double MinCheatGold = 1000;
        private const float PerformanceLogIntervalSeconds = 2f;

        private GameState _state;
        private IDiceTubDiagnostics _diagnostics;
        private string _freeDiceId;
        private int _maxDiceCount;
        private bool _isPerformanceLogOn;
        private float _performanceLogElapsed;
        private int _framesSinceLog;

        public void Construct(GameState state, IDiceTubDiagnostics diagnostics, string freeDiceId, int maxDiceCount)
        {
            _state = state;
            _diagnostics = diagnostics;
            _freeDiceId = freeDiceId;
            _maxDiceCount = maxDiceCount;
        }

        private void Awake()
        {
            enabled = Application.isEditor || Debug.isDebugBuild;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_state == null || keyboard == null)
            {
                return;
            }

            if (keyboard.gKey.wasPressedThisFrame)
            {
                GrantCheatGold();
            }

            if (keyboard.dKey.wasPressedThisFrame)
            {
                GrantFreeDice();
            }

            if (keyboard.pKey.wasPressedThisFrame)
            {
                _isPerformanceLogOn = !_isPerformanceLogOn;
                _performanceLogElapsed = 0f;
                _framesSinceLog = 0;
            }

            if (_isPerformanceLogOn)
            {
                LogPerformancePeriodically();
            }
        }

        private void GrantCheatGold()
        {
            _state.GrantGold(System.Math.Max(MinCheatGold, _state.Gold * (CheatGoldMultiplier - 1)));
        }

        private void GrantFreeDice()
        {
            int grantCount = Mathf.Min(FreeDiceCount, _maxDiceCount - _state.TotalDiceCount);
            if (grantCount > 0)
            {
                List<string> addedDiceIds = Enumerable.Repeat(_freeDiceId, grantCount).ToList();
                _state.ApplyDiceGrant(new DiceGrant(addedDiceIds, new List<DicePromotion>()));
            }
        }

        private void LogPerformancePeriodically()
        {
            _performanceLogElapsed += Time.unscaledDeltaTime;
            _framesSinceLog++;
            if (_performanceLogElapsed < PerformanceLogIntervalSeconds)
            {
                return;
            }

            float framesPerSecond = _framesSinceLog / _performanceLogElapsed;
            Debug.Log($"[DiceTubPerf] dice={_diagnostics.DieCount} awake={_diagnostics.AwakeDieCount} " +
                $"fps={framesPerSecond:0.0} step={_diagnostics.AverageStepMilliseconds:0.00}ms");
            _performanceLogElapsed = 0f;
            _framesSinceLog = 0;
        }
    }
}
