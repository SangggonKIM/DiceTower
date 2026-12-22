using Game.Core;
using Game.Data;
using Game.Ingame;
using Game.Outgame.Shop;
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
        [SerializeField] private DiceShopView _diceShopView;
        [SerializeField] private DiceTubSettings _diceTubSettings;
        [SerializeField] private DiceTubDriver _diceTubDriver;
        [SerializeField] private DiceTubRenderer _diceTubRenderer;
        [SerializeField] private DebugCheatInput _debugCheatInput;

        private DiceShopManager _diceShopManager;

        public void Compose(GameSession session)
        {
            BalanceTable balance = session.Tables.Balance;
            RollService rollService = CreateRollService(session.Tables, session.State);
            var diceTub = new DiceTubPhysics(_diceTubSettings, balance.MaxDiceCount);
            var rollFlow = new RollFlow(diceTub, rollService, session.State, balance);

            var diceKindRoller = new DiceKindRoller(session.Tables.Dice, new SystemRandomSource());
            _diceShopManager = new DiceShopManager(session.State, balance, diceKindRoller);
            var purchaseDiceUseCase = new PurchaseDiceUseCase(_diceShopManager, session.SaveGameUseCase);

            _diceTubDriver.Construct(rollFlow, diceTub);
            _diceTubRenderer.Construct(diceTub, rollFlow);
            _debugCheatInput.Construct(session.State, diceTub, balance.StartDiceId, balance.MaxDiceCount);
            _goldView.Construct(session.State);
            _rollButtonView.Construct(rollFlow);
            _rollResultView.Construct(rollService);
            _diceShopView.Construct(_diceShopManager, purchaseDiceUseCase);
        }

        private void OnDestroy()
        {
            // GameState는 씬보다 오래 살아서, 구독을 풀지 않으면 씬이 사라진 뒤에도 Manager가 이벤트를 받는다.
            _diceShopManager?.Dispose();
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
