using DG.Tweening;
using Game.Core;
using Game.Data;
using Game.Effects;
using Game.Ingame;
using Game.Outgame.Augment;
using Game.Outgame.Shop;
using Game.Outgame.Upgrade;
using Game.Outgame.UserData;
using Game.UI;
using UnityEngine;

namespace Game.App
{
    // GameScene의 조립 지점. GameBootstrapper가 씬을 연 직후 부팅 결과를 넘겨 준다.
    public sealed class GameSceneComposer : MonoBehaviour
    {
        // 착지 PERFECT 링이 주사위 수(최대 694)만큼 동시에 돌 수 있어서 기본 용량(200)보다 크게 잡는다.
        private const int TweenerCapacity = 1500;
        // 점수 연출이 점·동전마다 시퀀스를 하나씩 만든다(최대 30 + 10).
        private const int SequenceCapacity = 100;

        [SerializeField] private Camera _worldCamera;
        [SerializeField] private GoldView _goldView;
        [SerializeField] private RollButtonView _rollButtonView;
        [SerializeField] private RollResultView _rollResultView;
        [SerializeField] private RollScorePresenter _rollScorePresenter;
        [SerializeField] private FlyingIconSpawner _flyingIconSpawner;
        [SerializeField] private DiceShopView _diceShopView;
        [SerializeField] private UpgradePanelView _upgradePanelView;
        [SerializeField] private AutoRollToggleView _autoRollToggleView;
        [SerializeField] private ShakeGaugeView _shakeGaugeView;
        [SerializeField] private DiceTubSettings _diceTubSettings;
        [SerializeField] private DiceTubDriver _diceTubDriver;
        [SerializeField] private DiceTubRenderer _diceTubRenderer;
        [SerializeField] private DiceTubWobbleView _diceTubWobbleView;
        [SerializeField] private DebugCheatInput _debugCheatInput;
        [SerializeField] private PerfectClickInput _perfectClickInput;
        [SerializeField] private PerfectCatchRenderer _perfectCatchRenderer;
        [SerializeField] private FloatingTextSpawner _floatingTextSpawner;
        [SerializeField] private AugmentChoiceView _augmentChoiceView;
        [SerializeField] private AugmentProgressView _augmentProgressView;
        [SerializeField] private DiceEffectTextRenderer _diceEffectTextRenderer;
        [SerializeField] private ClearView _clearView;
        [SerializeField] private DropRatesView _dropRatesView;
        [SerializeField] private RollStatsView _rollStatsView;

        private DiceShopManager _diceShopManager;
        private UpgradeManager _upgradeManager;
        private AugmentManager _augmentManager;

        public void Compose(GameSession session)
        {
            DOTween.SetTweensCapacity(TweenerCapacity, SequenceCapacity);
            BalanceTable balance = session.Tables.Balance;
            var upgradeModifiers = new UpgradeModifierCalculator(session.State, session.Tables.Upgrade, new UpgradeEffectRegistry());
            var augmentModifiers = new AugmentModifierCalculator(session.State, session.Tables.Augment, new AugmentEffectRegistry());
            var diceKindRoller = new DiceKindRoller(session.Tables.Dice, new SystemRandomSource(), upgradeModifiers);
            var diceGrantPlanner = new DiceGrantPlanner(session.Tables.Dice, balance, diceKindRoller);
            RollService rollService = CreateRollService(session.Tables, session.State, upgradeModifiers, augmentModifiers, diceGrantPlanner);
            var diceTub = new DiceTubPhysics(_diceTubSettings, balance.MaxDiceCount);
            var perfectCatchTracker = new PerfectCatchTracker(rollService, balance.Perfect);
            var rollFlow = new RollFlow(
                diceTub,
                rollService,
                session.State,
                balance,
                new ShakeGauge(balance.Gauge),
                new ShakeGradeCalculator(balance.Gauge),
                perfectCatchTracker,
                new CompositeRollGate(new IRollGate[] { _augmentChoiceView, _clearView }),
                new NearestDiceFinder(diceTub),
                _rollScorePresenter);
            var autoRollTimer = new AutoRollTimer(rollFlow, session.State, upgradeModifiers);

            var saveAfterPurchaseUseCase = new SaveAfterPurchaseUseCase(session.SaveGameUseCase);
            _diceShopManager = new DiceShopManager(session.State, balance, diceKindRoller);
            var purchaseDiceUseCase = new PurchaseDiceUseCase(_diceShopManager, saveAfterPurchaseUseCase);
            _upgradeManager = new UpgradeManager(session.State, session.Tables.Upgrade);
            var purchaseUpgradeUseCase = new PurchaseUpgradeUseCase(_upgradeManager, saveAfterPurchaseUseCase);
            _augmentManager = new AugmentManager(session.State, session.Tables.Augment, new SystemRandomSource());
            var pickAugmentUseCase = new PickAugmentUseCase(_augmentManager, saveAfterPurchaseUseCase);

            _diceTubDriver.Construct(new IRollTicker[] { rollFlow, autoRollTimer, new PlayTimeTracker(session.State) }, diceTub);
            _diceTubRenderer.Construct(diceTub, rollFlow, _floatingTextSpawner);
            _diceTubWobbleView.Construct(rollFlow, _diceTubSettings, (float)balance.QuickShakeSeconds);
            _perfectClickInput.Construct(perfectCatchTracker, diceTub, _worldCamera);
            _perfectCatchRenderer.Construct(perfectCatchTracker, diceTub, _floatingTextSpawner);
            _debugCheatInput.Construct(session.State, diceTub, balance.StartDiceId, balance.MaxDiceCount);
            _goldView.Construct(session.State, rollService, _rollScorePresenter, balance.MaxDiceCount);
            _rollButtonView.Construct(rollFlow);
            _autoRollToggleView.Construct(autoRollTimer);
            _shakeGaugeView.Construct(rollFlow, balance.Gauge);
            _rollScorePresenter.Construct(rollService, diceTub, session.Tables.Combo, _flyingIconSpawner, _rollResultView, _worldCamera);
            _diceShopView.Construct(_diceShopManager, purchaseDiceUseCase, saveAfterPurchaseUseCase);
            _upgradePanelView.Construct(_upgradeManager, purchaseUpgradeUseCase, saveAfterPurchaseUseCase);
            _augmentChoiceView.Construct(_augmentManager, pickAugmentUseCase, saveAfterPurchaseUseCase, rollFlow);
            _augmentProgressView.Construct(_augmentManager);
            _diceEffectTextRenderer.Construct(rollFlow, diceTub, _floatingTextSpawner);
            _clearView.Construct(rollService, rollFlow);
            _dropRatesView.Construct(session.State, diceKindRoller, balance.Milestone);
            _rollStatsView.Construct(session.State, rollService, balance.ClearGold);
        }

        private void OnDestroy()
        {
            // GameState는 씬보다 오래 살아서, 구독을 풀지 않으면 씬이 사라진 뒤에도 Manager가 이벤트를 받는다.
            _diceShopManager?.Dispose();
            _upgradeManager?.Dispose();
            _augmentManager?.Dispose();
        }

        private static RollService CreateRollService(
            GameTables tables,
            GameState state,
            IUpgradeModifierSource upgradeModifiers,
            IAugmentModifierSource augmentModifiers,
            DiceGrantPlanner diceGrantPlanner)
        {
            var comboEvaluator = new ComboEvaluator(tables.Combo, new ComboRuleRegistry());
            var scoreCalculator = new RollScoreCalculator(comboEvaluator, tables.Balance.Milestone, tables.Balance.Perfect, upgradeModifiers, augmentModifiers);
            var faceRoller = new DiceFaceRoller(new SystemRandomSource());
            return new RollService(state, tables.Dice, tables.Balance, faceRoller, scoreCalculator, augmentModifiers, new DiceEffectRegistry(), diceGrantPlanner);
        }
    }
}
