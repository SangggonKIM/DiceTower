using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Common;
using Game.Data;
using Game.Outgame.Upgrade;
using Game.Outgame.UserData;
using UnityEngine;

namespace Game.UI
{
    // 기획서 10절 강화 목록(딜러의 베팅판). 칸은 UpgradeTable 행 수만큼 만든다(테이블에 강화를 추가해도 씬을 고치지 않게).
    public sealed class UpgradePanelView : ViewBase
    {
        [SerializeField] private UpgradeRowView _rowPrefab;
        [SerializeField] private Transform _rowParent;
        [SerializeField] private UpgradeLookTable _looks;
        [SerializeField] private ChipFlightView _chipFlights;
        [SerializeField] private UpgradeTooltipView _tooltip;
        [SerializeField] private PanelJoltView _panelJolt;
        [SerializeField] private BulbShowView _signBulbs;
        [SerializeField] private TimedStatusText _statusText;
        [Tooltip("이웃한 칸의 칩이 오르내리는 시점 차이(한 주기에 대한 비율).")]
        [SerializeField, Range(0f, 1f)] private float _idlePhaseStep = 0.23f;
        [Header("MAX 강화")]
        [Tooltip("여러 레벨을 한 번에 올릴 때 이어서 날리는 칩의 최대 개수.")]
        [SerializeField, Min(1)] private int _maxPurchaseChips = 3;
        [SerializeField, Min(0f)] private float _chipIntervalSeconds = 0.08f;
        [Header("소리")]
        [SerializeField] private SfxData _becameAffordableSfx;
        [SerializeField, Range(0f, 1f)] private float _becameAffordableVolume = 0.4f;

        private readonly List<UpgradeRowView> _rows = new List<UpgradeRowView>();
        private readonly Queue<(UpgradeRowView Row, bool IsMaxPurchase)> _waitingPurchases = new Queue<(UpgradeRowView Row, bool IsMaxPurchase)>();
        private UpgradeManager _upgradeManager;
        private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private ISfxPlayer _sfxPlayer;
        private bool? _hasAffordableUpgrade;

        public void Construct(
            UpgradeManager upgradeManager,
            PurchaseUpgradeUseCase purchaseUpgradeUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase,
            ISfxPlayer sfxPlayer)
        {
            _upgradeManager = upgradeManager;
            _purchaseUpgradeUseCase = purchaseUpgradeUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            _sfxPlayer = sfxPlayer;
            _tooltip.Hide();
            CreateRows();
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _upgradeManager.OnQuotesChanged += RenderRows;
            foreach (UpgradeRowView row in _rows)
            {
                row.OnPurchaseRequested += RequestPurchase;
                row.OnHoverChanged += ShowTooltip;
                row.OnStamped += _panelJolt.Jolt;
            }

            _hasAffordableUpgrade = null;
            RenderRows();
        }

        protected override void Unsubscribe()
        {
            _upgradeManager.OnQuotesChanged -= RenderRows;
            foreach (UpgradeRowView row in _rows)
            {
                row.OnPurchaseRequested -= RequestPurchase;
                row.OnHoverChanged -= ShowTooltip;
                row.OnStamped -= _panelJolt.Jolt;
            }

            _waitingPurchases.Clear();
            _tooltip.Hide();
        }

        private void CreateRows()
        {
            foreach (UpgradeRow upgrade in _upgradeManager.Upgrades)
            {
                UpgradeRowView row = Instantiate(_rowPrefab, _rowParent); // allow-instantiate: 화면을 만들 때 한 번만 만든다
                row.Bind(upgrade, _looks.FindLook(upgrade.Id), _sfxPlayer, _rows.Count * _idlePhaseStep);
                _rows.Add(row);
            }
        }

        private void RenderRows()
        {
            bool hasAffordableUpgrade = false;
            bool hasBecomeAffordable = false;
            foreach (UpgradeRowView row in _rows)
            {
                UpgradeQuote quote = _upgradeManager.CreateQuote(row.Upgrade.Id);
                hasAffordableUpgrade |= quote.CanPurchase;
                hasBecomeAffordable |= row.Render(quote, _upgradeManager.CreateMaxQuote(row.Upgrade.Id));
            }

            if (hasBecomeAffordable && _becameAffordableSfx != null)
            {
                _sfxPlayer.PlaySfx(_becameAffordableSfx, new SfxShape(_becameAffordableVolume, 1f));
            }

            LightSign(hasAffordableUpgrade);
        }

        private void LightSign(bool hasAffordableUpgrade)
        {
            if (_hasAffordableUpgrade == hasAffordableUpgrade)
            {
                return;
            }

            _hasAffordableUpgrade = hasAffordableUpgrade;
            if (hasAffordableUpgrade)
            {
                _signBulbs.Chase();
            }
            else
            {
                _signBulbs.TurnOff();
            }
        }

        private void ShowTooltip(UpgradeRowView row, bool isHovered)
        {
            if (isHovered)
            {
                _tooltip.Show(row.Upgrade.Name, row.Upgrade.Description, row.transform);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        // 산 직후 저장하는 동안에는 UseCase가 구매를 받지 않는다. 그 사이에 누른 것을 차례로 적어 두었다가 저장이 끝나는 대로 이어서 산다.
        private void RequestPurchase(UpgradeRowView row, bool isMaxPurchase)
        {
            _waitingPurchases.Enqueue((row, isMaxPurchase));
            PurchaseWaiting();
        }

        private void Update()
        {
            PurchaseWaiting();
        }

        private void PurchaseWaiting()
        {
            while (_waitingPurchases.Count > 0 && !_saveAfterPurchaseUseCase.IsSaving)
            {
                (UpgradeRowView row, bool isMaxPurchase) = _waitingPurchases.Dequeue();
                if (_upgradeManager.CreateQuote(row.Upgrade.Id).CanPurchase)
                {
                    PurchaseUpgrade(row, isMaxPurchase);
                }
            }
        }

        // 지급은 저장을 기다리기 전에 끝나므로, 돌아온 작업이 거절로 끝나 있지 않으면 산 것이다.
        private void PurchaseUpgrade(UpgradeRowView row, bool isMaxPurchase)
        {
            int previousLevel = _upgradeManager.CreateQuote(row.Upgrade.Id).Level;
            row.WaitForChip();
            Task<UpgradePurchaseResult> purchasing = isMaxPurchase
                ? _purchaseUpgradeUseCase.PurchaseMaxUpgradeAsync(row.Upgrade.Id, destroyCancellationToken)
                : _purchaseUpgradeUseCase.PurchaseUpgradeAsync(row.Upgrade.Id, destroyCancellationToken);
            if (!IsRejected(purchasing))
            {
                SendChips(row, previousLevel);
            }

            row.StopWaitingForChip();

            ReportSaveFailureAsync(purchasing).Forget();
        }

        // 여러 레벨을 올리면 칩을 이어 날리고, 칩이 꽂힐 때마다 숫자판이 나눠서 올라간다.
        private void SendChips(UpgradeRowView row, int previousLevel)
        {
            int levelCount = _upgradeManager.CreateQuote(row.Upgrade.Id).Level - previousLevel;
            int chipCount = Mathf.Min(levelCount, _maxPurchaseChips);
            for (int chipOrder = 1; chipOrder <= chipCount; chipOrder++)
            {
                int shownLevel = previousLevel + (levelCount * chipOrder / chipCount);
                row.WaitForChip();
                if (!_chipFlights.TryLaunch(row.Chip, (chipOrder - 1) * _chipIntervalSeconds, () => row.LandChip(shownLevel)))
                {
                    row.LandChip(shownLevel);
                }
            }
        }

        private static bool IsRejected(Task<UpgradePurchaseResult> purchasing)
        {
            return purchasing.Status == TaskStatus.RanToCompletion
                && purchasing.Result.Status != UpgradePurchaseStatus.Purchased
                && purchasing.Result.Status != UpgradePurchaseStatus.PurchasedButSaveFailed;
        }

        private async Task ReportSaveFailureAsync(Task<UpgradePurchaseResult> purchasing)
        {
            UpgradePurchaseResult result = await purchasing;
            if (result.Status == UpgradePurchaseStatus.PurchasedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }
    }
}
