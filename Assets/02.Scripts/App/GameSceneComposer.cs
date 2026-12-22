using Game.Core;
using Game.Data;
using Game.Ingame;
using Game.UI;
using UnityEngine;

namespace Game.App
{
    // GameScene의 조립 지점. GameBootstrapper가 씬을 연 직후 부팅 결과를 넘겨 준다.
    public sealed class GameSceneComposer : MonoBehaviour
    {
        [SerializeField] private GoldView _goldView;
        [SerializeField] private RollButtonView _rollButtonView;
        [SerializeField] private RollResultView _rollResultView;
        [SerializeField] private DiceTubSettings _diceTubSettings;
        [SerializeField] private DiceTubDriver _diceTubDriver;
        [SerializeField] private DiceTubRenderer _diceTubRenderer;
        [SerializeField] private DebugCheatInput _debugCheatInput;

        public void Compose(GameSession session)
        {
            BalanceTable balance = session.Tables.Balance;
            RollService rollService = CreateRollService(session.Tables, session.State);
            var diceTub = new DiceTubPhysics(_diceTubSettings, balance.MaxDiceCount);
            var rollFlow = new RollFlow(diceTub, rollService, session.State, balance);

            _diceTubDriver.Construct(rollFlow, diceTub);
            _diceTubRenderer.Construct(diceTub, rollFlow);
            _debugCheatInput.Construct(session.State, diceTub, balance.StartDiceId, balance.MaxDiceCount);
            _goldView.Construct(session.State);
            _rollButtonView.Construct(rollFlow);
            _rollResultView.Construct(rollService);
        }

        private static RollService CreateRollService(GameTables tables, GameState state)
        {
            var comboEvaluator = new ComboEvaluator(tables.Combo, new ComboRuleRegistry());
            var scoreCalculator = new RollScoreCalculator(comboEvaluator, tables.Balance.Milestone);
            var faceRoller = new DiceFaceRoller(new SystemRandomSource());
            return new RollService(state, tables.Dice, tables.Balance, faceRoller, scoreCalculator);
        }
    }
}
