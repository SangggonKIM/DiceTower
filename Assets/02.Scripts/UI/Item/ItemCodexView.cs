using System.Collections.Generic;
using Game.Common;
using Game.Data;
using Game.Outgame.Item;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 19-5절 아이템 도감: 도감 버튼·I키로 열고, 굴림은 막지 않는다. 16종을 다 찾으면 배너와 폭죽.
    public sealed class ItemCodexView : ViewBase
    {
        private const string TitlePrefix = "아이템 도감  발견 ";
        private const string CountSeparator = "/";
        private const string CompleteBanner = "CODEX COMPLETE!";
        private const float FireworkStartViewportY = 0.05f;
        private const float FireworkApexViewportY = 0.65f;
        private const int FireworkBurstCount = 2;

        private static readonly float[] FireworkViewportXs = { 0.3f, 0.5f, 0.7f };

        [SerializeField] private PopupToggle _popupToggle;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private ItemCodexCellView[] _cells;
        [SerializeField] private Color _completeColor = new Color(1f, 0.84f, 0.2f);
        [SerializeField] private Color[] _fireworkColors = { new Color(1f, 0.84f, 0.2f), new Color(1f, 0.17f, 0.84f), new Color(0f, 0.94f, 1f) };

        private ItemManager _itemManager;
        private IItemIconLookup _iconLookup;
        private IScreenBanner _screenBanner;
        private IFireworkLauncher _fireworkLauncher;
        private Camera _worldCamera;
        private int _discoveredCount;

        public void Construct(ItemManager itemManager, IItemIconLookup iconLookup, IScreenBanner screenBanner, IFireworkLauncher fireworkLauncher, Camera worldCamera)
        {
            _itemManager = itemManager;
            _iconLookup = iconLookup;
            _screenBanner = screenBanner;
            _fireworkLauncher = fireworkLauncher;
            _worldCamera = worldCamera;
            _discoveredCount = itemManager.CountDiscoveredItems();
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _itemManager.OnInventoryChanged += RefreshCodex;
            _popupToggle.OnOpened += RenderCells;
            RenderCells();
        }

        protected override void Unsubscribe()
        {
            _itemManager.OnInventoryChanged -= RefreshCodex;
            _popupToggle.OnOpened -= RenderCells;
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

            RenderCells();
        }

        private void RenderCells()
        {
            IReadOnlyList<ItemRow> items = _itemManager.AllItems;
            _titleText.text = TitlePrefix + _itemManager.CountDiscoveredItems() + CountSeparator + items.Count;
            for (int cellIndex = 0; cellIndex < _cells.Length; cellIndex++)
            {
                bool hasItem = cellIndex < items.Count;
                _cells[cellIndex].gameObject.SetActive(hasItem);
                if (hasItem)
                {
                    ItemRow item = items[cellIndex];
                    _cells[cellIndex].Render(item, _iconLookup.FindIcon(item), _itemManager.IsDiscovered(item.Id), _itemManager.IsOwned(item.Id));
                }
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
