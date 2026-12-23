using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Common;
using Game.Data;
using Game.Outgame.Item;
using Game.Outgame.UserData;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 19-5절 아이템 도감: 도감 버튼·I키로 열고, 굴림은 막지 않는다. 16종을 다 찾으면 배너와 폭죽.
    // 다 찾은 뒤에는 칸을 눌러 가지지 않은 아이템을 바로 장착한다(가득 찼으면 바꿀 칸을 고른다).
    public sealed class ItemCodexView : ViewBase
    {
        private const string TitlePrefix = "아이템 도감  발견 ";
        private const string CountSeparator = "/";
        private const string CompleteBanner = "CODEX COMPLETE!";
        private const string CollectHint = "16종을 모두 찾으면 원하는 아이템을 골라 장착할 수 있습니다";
        private const string EquipHint = "도감 완성! 장착할 아이템을 누르세요";
        private const string ReplaceHint = "바꿀 보유 아이템을 고르세요 (다시 누르면 취소)";
        private const float FireworkStartViewportY = 0.05f;
        private const float FireworkApexViewportY = 0.65f;
        private const int FireworkBurstCount = 2;
        private const int NoSelection = -1;

        private static readonly float[] FireworkViewportXs = { 0.3f, 0.5f, 0.7f };

        [SerializeField] private PopupToggle _popupToggle;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private ItemCodexCellView[] _cells;
        [SerializeField] private ItemReplaceRowView _replaceRow;
        [SerializeField] private TimedStatusText _statusText;
        [SerializeField] private Color _completeColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color[] _fireworkColors = { new Color(1f, 0.84f, 0.2f), new Color(1f, 0.17f, 0.84f), new Color(0f, 0.94f, 1f) };

        private ItemManager _itemManager;
        private EquipCodexItemUseCase _equipCodexItemUseCase;
        private SaveAfterPurchaseUseCase _saveAfterPurchaseUseCase;
        private IItemIconLookup _iconLookup;
        private IScreenBanner _screenBanner;
        private IFireworkLauncher _fireworkLauncher;
        private Camera _worldCamera;
        private int _discoveredCount;
        private int _selectedCell = NoSelection;

        public void Construct(
            ItemManager itemManager,
            EquipCodexItemUseCase equipCodexItemUseCase,
            SaveAfterPurchaseUseCase saveAfterPurchaseUseCase,
            IItemIconLookup iconLookup,
            IScreenBanner screenBanner,
            IFireworkLauncher fireworkLauncher,
            Camera worldCamera)
        {
            _itemManager = itemManager;
            _equipCodexItemUseCase = equipCodexItemUseCase;
            _saveAfterPurchaseUseCase = saveAfterPurchaseUseCase;
            _iconLookup = iconLookup;
            _screenBanner = screenBanner;
            _fireworkLauncher = fireworkLauncher;
            _worldCamera = worldCamera;
            _discoveredCount = itemManager.CountDiscoveredItems();
            for (int cellIndex = 0; cellIndex < _cells.Length; cellIndex++)
            {
                _cells[cellIndex].Bind(cellIndex, PickCell);
            }

            _replaceRow.Bind(ReplaceSlot, ShowReplaceSlotDescription);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _itemManager.OnInventoryChanged += RefreshCodex;
            _itemManager.OnRewardChanged += RenderCodex;
            _saveAfterPurchaseUseCase.OnSavingChanged += RenderCodexBySaving;
            _popupToggle.OnOpened += ResetSelectionAndRender;
            RenderCodex();
        }

        protected override void Unsubscribe()
        {
            _itemManager.OnInventoryChanged -= RefreshCodex;
            _itemManager.OnRewardChanged -= RenderCodex;
            _saveAfterPurchaseUseCase.OnSavingChanged -= RenderCodexBySaving;
            _popupToggle.OnOpened -= ResetSelectionAndRender;
        }

        private void RefreshCodex()
        {
            int previousCount = _discoveredCount;
            _discoveredCount = _itemManager.CountDiscoveredItems();
            int totalCount = _itemManager.AllItems.Count;
            if (previousCount < totalCount && _discoveredCount >= totalCount)
            {
                CelebrateCompletion();
            }

            _selectedCell = NoSelection;
            RenderCodex();
        }

        private void RenderCodexBySaving(bool isSaving)
        {
            RenderCodex();
        }

        private void ResetSelectionAndRender()
        {
            _selectedCell = NoSelection;
            RenderCodex();
        }

        private void RenderCodex()
        {
            IReadOnlyList<ItemRow> items = _itemManager.AllItems;
            _titleText.text = TitlePrefix + _itemManager.CountDiscoveredItems() + CountSeparator + items.Count;
            _hintText.text = ChooseHint();
            for (int cellIndex = 0; cellIndex < _cells.Length; cellIndex++)
            {
                bool hasItem = cellIndex < items.Count;
                _cells[cellIndex].gameObject.SetActive(hasItem);
                if (hasItem)
                {
                    RenderCell(cellIndex, items[cellIndex]);
                }
            }

            bool isChoosingReplacement = _selectedCell != NoSelection;
            _replaceRow.gameObject.SetActive(isChoosingReplacement);
            if (isChoosingReplacement)
            {
                _replaceRow.Render(_itemManager.ListOwnedItems(), _iconLookup, !_saveAfterPurchaseUseCase.IsSaving);
            }
        }

        private void RenderCell(int cellIndex, ItemRow item)
        {
            int emptySlotOrNone = _itemManager.IsInventoryFull ? 0 : ItemClaim.NoSlot;
            bool isPickable = !_saveAfterPurchaseUseCase.IsSaving && _itemManager.CanEquipFromCodex(item.Id, emptySlotOrNone);
            _cells[cellIndex].Render(
                item,
                _iconLookup.FindIcon(item),
                _itemManager.IsDiscovered(item.Id),
                _itemManager.IsOwned(item.Id),
                cellIndex == _selectedCell,
                isPickable);
        }

        private string ChooseHint()
        {
            if (!_itemManager.IsCodexComplete)
            {
                return CollectHint;
            }

            return _selectedCell == NoSelection ? EquipHint : ReplaceHint;
        }

        private void PickCell(int cellIndex)
        {
            if (cellIndex == _selectedCell)
            {
                _selectedCell = NoSelection;
                RenderCodex();
                return;
            }

            if (!_itemManager.IsInventoryFull)
            {
                EquipAndReport(cellIndex, ItemClaim.NoSlot);
                return;
            }

            _selectedCell = cellIndex;
            RenderCodex();
        }

        private void ReplaceSlot(int slot)
        {
            if (_selectedCell != NoSelection)
            {
                EquipAndReport(_selectedCell, slot);
            }
        }

        private void ShowReplaceSlotDescription(int slot, bool isHovered)
        {
            ItemRow owned = _replaceRow.FindItem(slot);
            if (owned != null)
            {
                _hintText.text = isHovered ? owned.Name + " : " + owned.Description : ChooseHint();
            }
        }

        private void EquipAndReport(int cellIndex, int replacedSlot)
        {
            EquipAndReportAsync(_itemManager.AllItems[cellIndex].Id, replacedSlot).Forget();
        }

        private async Task EquipAndReportAsync(string itemId, int replacedSlot)
        {
            ItemClaimResult result = await _equipCodexItemUseCase.EquipItemAsync(itemId, replacedSlot, destroyCancellationToken);
            if (result.Status == ItemClaimStatus.ClaimedButSaveFailed)
            {
                _statusText.Show(StatusMessages.PurchaseSaveFailed);
            }
        }

        private void CelebrateCompletion()
        {
            _screenBanner.ShowBanner(CompleteBanner, _completeColor);
            for (int fireworkIndex = 0; fireworkIndex < FireworkViewportXs.Length; fireworkIndex++)
            {
                float viewportX = FireworkViewportXs[fireworkIndex];
                Vector2 from = _worldCamera.ViewportToWorldPoint(new Vector3(viewportX, FireworkStartViewportY, 0f));
                Vector2 apex = _worldCamera.ViewportToWorldPoint(new Vector3(viewportX, FireworkApexViewportY, 0f));
                _fireworkLauncher.Launch(from, apex, _fireworkColors[fireworkIndex % _fireworkColors.Length], FireworkBurstCount);
            }
        }
    }
}
