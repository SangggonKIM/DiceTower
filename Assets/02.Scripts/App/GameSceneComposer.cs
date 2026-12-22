using Game.Core;
using Game.Data;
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

        public void Compose(GameSession session)
        {
            RollService rollService = CreateRollService(session.Tables, session.State);

            _goldView.Construct(session.State);
            _rollButtonView.Construct(rollService);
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
