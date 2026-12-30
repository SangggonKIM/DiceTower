using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Effects;
using Game.Ingame;
using Game.Outgame.Augment;
using Game.Outgame.Item;
using Game.Outgame.Record;
using Game.Outgame.Shop;
using Game.Outgame.Upgrade;
using Game.Outgame.UserData;
using Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.App
{
    // GameScene의 조립 지점. GameBootstrapper가 씬을 연 직후 부팅 결과를 넘겨 준다.
    public sealed class GameSceneComposer : MonoBehaviour
    {
        public const string SceneName = "GameScene";

        // 입장·승급·폭죽 연출이 주사위 수(최대 694)만큼 한꺼번에 생길 수 있어서 기본 용량(200)보다 크게 잡는다.
        private const int TweenerCapacity = 3000;
        // 점수 연출이 스텝마다 숫자 펄스를, 젬·동전마다 비행 시퀀스를 만든다.
        private const int SequenceCapacity = 250;

        [SerializeField] private Camera _worldCamera;
        [SerializeField] private GoldView _goldView;
        [SerializeField] private RollButtonView _rollButtonView;
        [SerializeField] private RollSlotPresenter _rollSlotPresenter;
        [SerializeField] private RollResultView _rollResultView;
        [SerializeField] private RollScorePresenter _rollScorePresenter;
        [SerializeField] private DiceScoreEffects _diceScoreEffects;
        [SerializeField] private PayoutPresenter _payoutPresenter;
        [SerializeField] private GoldGainEffects _goldGainEffects;
        [SerializeField] private ScoreFireEffects _scoreFireEffects;
        [SerializeField] private FlyingIconSpawner _flyingIconSpawner;
        [SerializeField] private DiceShopView _diceShopView;
        [SerializeField] private DiceShopView _diceRankUpView;
        [SerializeField] private CoinBuyButtonView _purchaseCoinButton;
        [SerializeField] private CoinBuyButtonView _rankUpCoinButton;
        [SerializeField] private QuantityRaiseEffects _purchaseQuantityRaiseEffects;
        [SerializeField] private QuantityRaiseEffects _rankUpQuantityRaiseEffects;
        [SerializeField] private SelectedQuantityTooltipPresenter _purchaseQuantityTooltipPresenter;
        [SerializeField] private SelectedQuantityTooltipPresenter _rankUpQuantityTooltipPresenter;
        [SerializeField] private ShopPanelSwitchView _shopPanelSwitchView;
        [SerializeField] private UpgradePanelView _upgradePanelView;
        [SerializeField] private AutoRollToggleView _autoRollToggleView;
        [SerializeField] private JackpotGaugeView _jackpotGaugeView;
        [SerializeField] private DiceTubSettings _diceTubSettings;
        [SerializeField] private DiceTubDriver _diceTubDriver;
        [SerializeField] private DiceTubRenderer _diceTubRenderer;
        [SerializeField] private TubLidView _tubLidView;
        [SerializeField] private TubSwingView _tubSwingView;
        [SerializeField] private TubShakeEffects _tubShakeEffects;
        [SerializeField] private TubAfterimageView _tubAfterimageView;
        [SerializeField] private TubChargeGlowView _tubChargeGlowView;
        [SerializeField] private DebugCheatInput _debugCheatInput;
        [SerializeField] private FloatingTextSpawner _floatingTextSpawner;
        [SerializeField] private AugmentChoiceView _augmentChoiceView;
        [SerializeField] private AugmentGlassView _augmentGlassView;
        [SerializeField] private AugmentIconLibrary _augmentIconLibrary;
        [SerializeField] private AugmentIceBoxView _augmentIceBoxView;
        [SerializeField] private AugmentGoldTooltipPresenter _augmentGoldTooltipPresenter;
        [SerializeField] private DiceEffectTextRenderer _diceEffectTextRenderer;
        [SerializeField] private ClearView _clearView;
        [SerializeField] private ClearStatsView _clearStatsView;
        [SerializeField] private DiceScoreboardView _diceScoreboardView;
        [SerializeField] private DiceShowcaseView _diceShowcaseView;
        [SerializeField] private MilestoneBeltView _milestoneBeltView;
        [SerializeField] private MilestoneTooltipPresenter _milestoneTooltipPresenter;
        [SerializeField] private DiceCountTooltipPresenter _diceCountTooltipPresenter;
        [SerializeField] private RollStatsView _rollStatsView;
        [SerializeField] private JackpotBoardView _jackpotBoardView;
        [SerializeField] private GameFeelService _gameFeelService;
        [SerializeField] private PerfectHitEffects _perfectHitEffects;
        [SerializeField] private ParticleBurstSpawner _particleBurstSpawner;
        [SerializeField] private ScreenBannerView _screenBannerView;
        [SerializeField] private RarityRevealEffects _rarityRevealEffects;
        [SerializeField] private LuckySixEffects _luckySixEffects;
        [SerializeField] private ShakeGradeEffects _shakeGradeEffects;
        [SerializeField] private PayoutArrowView _payoutArrowView;
        [SerializeField] private PanelHatchView _panelHatchView;
        [SerializeField] private RankUpEffects _rankUpEffects;
        [SerializeField] private BeamSpawner _beamSpawner;
        [SerializeField] private GameSpeedToggleView _gameSpeedToggleView;
        [SerializeField] private RollOptionTooltipPresenter _rollOptionTooltipPresenter;
        [SerializeField] private CameraKickView _cameraKickView;
        [SerializeField] private FireworkBurstSpawner _fireworkBurstSpawner;
        [SerializeField] private FireworkLauncher _fireworkLauncher;
        [SerializeField] private EndingFinale _endingFinale;
        [SerializeField] private EndingFireworks _endingFireworks;
        [SerializeField] private EndingHudHider _endingHudHider;
        [SerializeField] private EndingTubHider _endingTubHider;
        [SerializeField] private ItemIconLibrary _itemIconLibrary;
        [SerializeField] private ItemInventoryView _itemInventoryView;
        [SerializeField] private ItemRewardView _itemRewardView;
        [SerializeField] private ItemTriggerEffects _itemTriggerEffects;
        [SerializeField] private GiftBoxOpenEffects _giftBoxOpenEffects;
        [SerializeField] private ItemDieMarkRenderer _itemDieMarkRenderer;
        [SerializeField] private ItemCodexView _itemCodexView;
        [SerializeField] private CodexDealView _codexDealView;
        [SerializeField] private SettingsView _settingsView;
        [SerializeField] private PopupMotionView[] _popupMotions;
        [SerializeField] private GameSceneBgmPresenter _gameSceneBgmPresenter;
        [SerializeField] private BannerFireworkCelebration _celebration;
        [SerializeField] private RecordGoalCelebrationView _recordGoalCelebrationView;
        [SerializeField] private RollSfxPresenter _rollSfxPresenter;
        [SerializeField] private ExplosiveSfxPresenter _explosiveSfxPresenter;
        [SerializeField] private RollScoreSfxPresenter _rollScoreSfxPresenter;
        [SerializeField] private PurchaseSfxPresenter _purchaseSfxPresenter;
        [SerializeField] private ButtonSfxPresenter _buttonSfxPresenter;
        [SerializeField] private ButtonMotionPresenter _buttonMotionPresenter;
        [SerializeField] private MilestoneSfxPresenter _milestoneSfxPresenter;
        [SerializeField] private AugmentSfxPresenter _augmentSfxPresenter;
        [SerializeField] private AugmentGlassSfxPresenter _augmentGlassSfxPresenter;
        [SerializeField] private ItemSfxPresenter _itemSfxPresenter;
        [SerializeField] private EndingSfxPresenter _endingSfxPresenter;
        [SerializeField] private HatchSfxPresenter _hatchSfxPresenter;
        [SerializeField] private LightSweepSpawner _lightSweepSpawner;
        [SerializeField] private ItemSwapEffects _itemSwapEffects;
        [SerializeField] private ItemNewStampEffects _itemNewStampEffects;
        [SerializeField] private LootShowView _lootShowView;
        [SerializeField] private SfxSyncTimings _sfxSyncTimings;
        [SerializeField] private SfxData _genesisRainSfx;

        private DiceShopManager _diceShopManager;
        private DiceRankUpManager _diceRankUpManager;
        private RecordGoalManager _recordGoalManager;
        private UpgradeManager _upgradeManager;
        private AugmentManager _augmentManager;
        private ItemManager _itemManager;
        private GiftBoxService _giftBoxService;

        // 씬을 연 쪽(GameBootstrapper, TestGameBootstrapper)이 함께 쓴다.
        public static void ComposeScene(Scene scene, GameSession session)
        {
            foreach (GameObject rootObject in scene.GetRootGameObjects())
            {
                if (rootObject.TryGetComponent(out GameSceneComposer composer))
                {
                    composer.Compose(session);
                    return;
                }
            }

            Debug.LogError($"{SceneName} 루트에 {nameof(GameSceneComposer)}가 없어 게임 화면을 조립하지 못했습니다.");
        }

        public void Compose(GameSession session)
        {
            DOTween.SetTweensCapacity(TweenerCapacity, SequenceCapacity);
            BalanceTable balance = session.Tables.Balance;
            var itemModifiers = new ItemModifierCalculator(session.State, session.Tables.Item, new ItemEffectRegistry());
            var upgradeModifiers = new ItemAdjustedUpgradeModifierSource(
                new UpgradeModifierCalculator(session.State, session.Tables.Upgrade, new UpgradeEffectRegistry()),
                itemModifiers);
            var augmentModifiers = new AugmentModifierCalculator(session.State, session.Tables.Augment, new AugmentEffectRegistry());
            var diceKindRoller = new DiceKindRoller(session.Tables.Dice, new SystemRandomSource(), upgradeModifiers);
            var diceGrantPlanner = new DiceGrantPlanner(session.Tables.Dice, balance, diceKindRoller);
            RollService rollService = CreateRollService(session.Tables, session.State, upgradeModifiers, augmentModifiers, itemModifiers, diceGrantPlanner);
            _giftBoxService = new GiftBoxService(session.State, session.Tables.Item, itemModifiers);
            var hatchEntry = new DiceHatchEntry(_diceTubSettings, new FreeDiceRain(_sfxSyncTimings.GenesisRain, SfxData.HitSecondsOf(_genesisRainSfx)));
            var impactSensor = new DiceImpactSensor(_diceTubSettings);
            var diceTub = new DiceTubPhysics(_diceTubSettings, hatchEntry, impactSensor, _tubSwingView, balance.MaxDiceCount);
            var shakeGradeCalculator = new ShakeGradeCalculator(balance.Gauge);
            var rollFlow = new RollFlow(
                diceTub,
                rollService,
                session.State,
                balance,
                new ShakeGauge(balance.Gauge),
                shakeGradeCalculator,
                new CompositeRollGate(new IRollGate[] { _settingsView, _itemRewardView, _augmentChoiceView, _clearView, hatchEntry }),
                _clearView,
                new NearestDiceFinder(diceTub),
                _rollScorePresenter,
                _giftBoxService,
                new DiceLineup(new SystemRandomSource()));
            var autoRollTimer = new AutoRollTimer(rollFlow, session.State, upgradeModifiers);
            var potOfGoldTimer = new PotOfGoldTimer(rollFlow, session.State, itemModifiers, _clearView);

            var saveAfterPurchaseUseCase = new SaveAfterPurchaseUseCase(session.SaveGameUseCase);
            _diceShopManager = new DiceShopManager(session.State, balance, diceKindRoller, itemModifiers);
            var purchaseDiceUseCase = new PurchaseFromShopUseCase(_diceShopManager, saveAfterPurchaseUseCase);
            _diceRankUpManager = new DiceRankUpManager(session.State, session.Tables.Dice, balance);
            var purchaseRankUpUseCase = new PurchaseFromShopUseCase(_diceRankUpManager, saveAfterPurchaseUseCase);
            _recordGoalManager = new RecordGoalManager(session.State, rollService, balance);
            _upgradeManager = new UpgradeManager(session.State, session.Tables.Upgrade);
            var purchaseUpgradeUseCase = new PurchaseUpgradeUseCase(_upgradeManager, saveAfterPurchaseUseCase);
            _augmentManager = new AugmentManager(session.State, session.Tables.Augment, new SystemRandomSource(), itemModifiers);
            var pickAugmentUseCase = new PickAugmentUseCase(_augmentManager, saveAfterPurchaseUseCase);
            _itemManager = new ItemManager(session.State, session.Tables.Item, itemModifiers, _giftBoxService, new SystemRandomSource());
            var claimItemUseCase = new ClaimItemUseCase(_itemManager, saveAfterPurchaseUseCase);

            _diceTubDriver.Construct(new IRollTicker[] { rollFlow, autoRollTimer, potOfGoldTimer, new PlayTimeTracker(session.State) }, diceTub);
            _diceTubRenderer.Construct(diceTub, rollFlow, _giftBoxService);
            ConstructTubShake(rollFlow, (float)balance.Gauge.MaxValue, session);
            _debugCheatInput.Construct(session.State, diceTub, balance.StartDiceId, balance.MaxDiceCount);
            _goldView.Construct(session.State, rollService, _payoutPresenter);
            _goldGainEffects.Construct(_payoutPresenter, _gameFeelService, _particleBurstSpawner);
            _rollButtonView.Construct(rollFlow, hatchEntry, session.GameCursor);
            _rollSlotPresenter.Construct(rollFlow, hatchEntry, session.SfxPlayer, balance.Gauge.MaxValue);
            _autoRollToggleView.Construct(autoRollTimer, session.SfxPlayer);
            _jackpotGaugeView.Construct(rollFlow, shakeGradeCalculator, balance.Gauge, session.SfxPlayer, _gameFeelService);
            _perfectHitEffects.Construct(session.SfxPlayer, session.BgmDucker, _gameFeelService);
            _diceScoreEffects.Construct(diceTub, _diceTubRenderer, _floatingTextSpawner, _flyingIconSpawner, _gameFeelService, _particleBurstSpawner, _rollResultView);
            _payoutPresenter.Construct(_flyingIconSpawner, _rollResultView);
            _scoreFireEffects.Construct(session.State, _payoutPresenter, session.SfxPlayer, session.SfxLoopPlayer, _gameFeelService, _particleBurstSpawner);
            _rollScorePresenter.Construct(
                rollService,
                rollFlow,
                diceTub,
                session.Tables.Combo,
                _recordGoalManager,
                _gameFeelService,
                _perfectHitEffects,
                _rollResultView,
                _clearView);
            _purchaseCoinButton.Construct(session.SfxPlayer);
            _rankUpCoinButton.Construct(session.SfxPlayer);
            _diceShopView.Construct(_diceShopManager, purchaseDiceUseCase, saveAfterPurchaseUseCase);
            _diceRankUpView.Construct(_diceRankUpManager, purchaseRankUpUseCase, saveAfterPurchaseUseCase);
            _shopPanelSwitchView.Construct(_diceRankUpManager);
            _upgradePanelView.Construct(_upgradeManager, purchaseUpgradeUseCase, saveAfterPurchaseUseCase, session.SfxPlayer);
            // 증강 선택창은 열릴 때 획득 카드가 열려 있는지 묻는다. 저장 기록에 남은 증강 선택이 있으면 연결 즉시 열리므로 획득 카드를 먼저 연결한다.
            _purchaseQuantityRaiseEffects.Construct(session.SfxPlayer);
            _rankUpQuantityRaiseEffects.Construct(session.SfxPlayer);
            _purchaseQuantityTooltipPresenter.Construct(_diceShopManager);
            _rankUpQuantityTooltipPresenter.Construct(_diceRankUpManager);
            _itemSwapEffects.Construct(session.SfxPlayer);
            _itemNewStampEffects.Construct(session.SfxPlayer);
            _lootShowView.Construct(session.SfxPlayer, session.BgmDucker);
            _itemRewardView.Construct(_itemManager, claimItemUseCase, saveAfterPurchaseUseCase, _itemIconLibrary, rollFlow, _clearView);
            // 연결 즉시 열리는 선택창의 소리도 나도록 소리를 먼저 연결한다.
            _augmentSfxPresenter.Construct(session.SfxPlayer, _augmentChoiceView, session.State);
            _augmentChoiceView.Construct(_augmentManager, _augmentIconLibrary, pickAugmentUseCase, saveAfterPurchaseUseCase, rollFlow, new IModalScreen[] { _clearView, _itemRewardView }, session.SfxPlayer);
            _itemInventoryView.Construct(_itemManager, _itemIconLibrary, rollService, session.State, potOfGoldTimer);
            _itemTriggerEffects.Construct(rollService, potOfGoldTimer, _itemInventoryView, _screenBannerView, _gameFeelService, _flyingIconSpawner);
            _giftBoxOpenEffects.Construct(_giftBoxService, diceTub, _gameFeelService, _beamSpawner, _particleBurstSpawner, _floatingTextSpawner);
            _itemDieMarkRenderer.Construct(rollFlow, rollService, diceTub, _floatingTextSpawner);
            foreach (PopupMotionView popupMotion in _popupMotions)
            {
                popupMotion.Construct(session.SfxPlayer);
            }

            _codexDealView.Construct(session.SfxPlayer);
            _itemCodexView.Construct(
                _itemManager,
                new EquipCodexItemUseCase(_itemManager, saveAfterPurchaseUseCase),
                saveAfterPurchaseUseCase,
                _itemIconLibrary,
                _celebration);
            _settingsView.Construct(session.SettingsManager, session.ChangeVolumeUseCase, session.SfxPlayer, session.BgmMuffler);
            _augmentGlassView.Construct(_augmentManager);
            _augmentIceBoxView.Construct(_augmentManager, _augmentIconLibrary, session.State, _augmentGlassView);
            _augmentGoldTooltipPresenter.Construct(_augmentManager);
            _augmentGlassSfxPresenter.Construct(session.SfxPlayer, _augmentGlassView, _augmentIceBoxView);
            _diceEffectTextRenderer.Construct(rollFlow, diceTub, _floatingTextSpawner);
            _fireworkBurstSpawner.Construct(_gameFeelService, _cameraKickView);
            _fireworkLauncher.Construct(session.SfxPlayer);
            _endingFinale.Construct(_fireworkLauncher, _gameFeelService, _cameraKickView, _screenBannerView, session.SfxPlayer);
            _celebration.Construct(_screenBannerView, _fireworkLauncher, _worldCamera);
            _endingFireworks.Construct(rollFlow, diceTub, _diceTubRenderer, _fireworkLauncher, _particleBurstSpawner);
            _clearStatsView.Construct(session.SfxPlayer);
            _clearView.Construct(rollService, rollFlow, _gameFeelService, _endingFireworks, _fireworkLauncher);
            _endingHudHider.Construct(_clearView);
            _endingTubHider.Construct(_clearView);
            _gameSceneBgmPresenter.Construct(session.BgmPlayer, _clearView);
            _diceScoreboardView.Construct(session.State, balance.Milestone, balance.MaxDiceCount, session.SfxPlayer, _gameFeelService);
            _diceShowcaseView.Construct(session.State, diceKindRoller, session.SfxPlayer);
            _milestoneBeltView.Construct(_diceScoreboardView, session.State, balance.Milestone, balance.MaxDiceCount, itemModifiers, _gameFeelService);
            _milestoneTooltipPresenter.Construct(session.State, balance.Milestone, balance.MaxDiceCount, itemModifiers);
            _diceCountTooltipPresenter.Construct(session.State, balance.Milestone, balance.MaxDiceCount);
            _rollStatsView.Construct(session.State, rollService);
            _jackpotBoardView.Construct(_recordGoalManager, rollFlow, session.SfxPlayer);
            _recordGoalCelebrationView.Construct(_recordGoalManager, rollFlow, _celebration);
            _rarityRevealEffects.Construct(rollFlow, hatchEntry, diceTub, _gameFeelService, _particleBurstSpawner, _floatingTextSpawner, _screenBannerView, session.SfxPlayer, _lightSweepSpawner);
            _luckySixEffects.Construct(rollFlow, diceTub, _diceTubRenderer, _gameFeelService, _particleBurstSpawner, _floatingTextSpawner, session.SfxPlayer);
            _shakeGradeEffects.Construct(rollFlow, session.SfxPlayer, _perfectHitEffects, _gameFeelService, _particleBurstSpawner);
            _payoutArrowView.Construct(_payoutPresenter);
            _panelHatchView.Construct(hatchEntry, _diceTubSettings.Hatch.HatchSeconds);
            _rankUpEffects.Construct(rollFlow, diceTub, _diceTubRenderer, _diceTubRenderer, _beamSpawner, _particleBurstSpawner, _floatingTextSpawner, session.SfxPlayer);
            var gameSpeedCycle = new GameSpeedCycle(balance.SpeedOptions, _gameFeelService);
            _gameSpeedToggleView.Construct(gameSpeedCycle, session.SfxPlayer);
            _rollOptionTooltipPresenter.Construct(autoRollTimer, gameSpeedCycle);
            _rollSfxPresenter.Construct(session.SfxPlayer, session.SfxLoopPlayer, rollFlow, rollFlow, impactSensor, hatchEntry, balance.Gauge.MaxValue);
            _explosiveSfxPresenter.Construct(session.SfxPlayer, rollFlow);
            _hatchSfxPresenter.Construct(session.SfxPlayer, hatchEntry);
            _rollScoreSfxPresenter.Construct(session.SfxPlayer, _rollScorePresenter, _payoutPresenter, session.Tables.Combo);
            _purchaseSfxPresenter.Construct(session.SfxPlayer, session.State);
            _buttonSfxPresenter.Construct(session.SfxPlayer);
            _buttonMotionPresenter.Construct();
            _milestoneSfxPresenter.Construct(session.SfxPlayer, _milestoneBeltView);
            _itemSfxPresenter.Construct(session.SfxPlayer, hatchEntry, _giftBoxService, _itemRewardView, _itemTriggerEffects, session.State);
            _endingSfxPresenter.Construct(session.SfxPlayer, _clearView);
        }

        private void ConstructTubShake(RollFlow rollFlow, float maxGaugeValue, GameSession session)
        {
            _tubLidView.Construct(rollFlow, session.SfxPlayer);
            _tubSwingView.Construct(rollFlow, _tubLidView, maxGaugeValue);
            _tubShakeEffects.Construct(_tubLidView, _tubSwingView, session.SfxPlayer, _gameFeelService, _particleBurstSpawner);
            _tubAfterimageView.Construct(_tubSwingView);
            _tubChargeGlowView.Construct(rollFlow, maxGaugeValue);
        }

        private void OnDestroy()
        {
            // GameState는 씬보다 오래 살아서, 구독을 풀지 않으면 씬이 사라진 뒤에도 Manager가 이벤트를 받는다.
            _diceShopManager?.Dispose();
            _diceRankUpManager?.Dispose();
            _recordGoalManager?.Dispose();
            _upgradeManager?.Dispose();
            _augmentManager?.Dispose();
            _itemManager?.Dispose();
            _giftBoxService?.Dispose();
        }

        private static RollService CreateRollService(
            GameTables tables,
            GameState state,
            IUpgradeModifierSource upgradeModifiers,
            IAugmentModifierSource augmentModifiers,
            IItemModifierSource itemModifiers,
            DiceGrantPlanner diceGrantPlanner)
        {
            var comboEvaluator = new ComboEvaluator(tables.Combo, new ComboRuleRegistry());
            var scoreCalculator = new RollScoreCalculator(comboEvaluator, tables.Balance.Milestone, upgradeModifiers, augmentModifiers);
            var faceRoller = new DiceFaceRoller(new SystemRandomSource());
            return new RollService(
                state,
                tables.Dice,
                tables.Balance,
                faceRoller,
                scoreCalculator,
                augmentModifiers,
                new DiceEffectRegistry(),
                diceGrantPlanner,
                itemModifiers,
                new ItemRollPlanner(new SystemRandomSource()));
        }
    }
}
