using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Outgame.Upgrade;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    // 베팅판의 강화 한 칸. 구독과 구매는 UpgradePanelView가 맡고, 이 칸은 받은 견적을 그리고 산 순간의 연출을 이어 준다.
    // 연출은 보여 주기만 하고 입력을 막지 않는다.
    public sealed class UpgradeRowView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _buyButton;
        [SerializeField] private UnaffordablePress _unaffordablePress;
        [SerializeField] private Image _plate;
        [SerializeField] private Sprite _affordablePlate;
        [SerializeField] private Sprite _unaffordablePlate;
        [SerializeField] private Sprite _hoveredPlate;
        [SerializeField] private RectTransform _propParent;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _shortDescriptionText;
        [SerializeField] private Color _nameColor = Color.yellow;
        [SerializeField] private Color _descriptionColor = Color.white;
        [SerializeField] private Color _unaffordableTextColor = Color.gray;
        [SerializeField] private LevelBoardView _levelBoard;
        [SerializeField] private UpgradeChipView _chip;
        [SerializeField] private UpgradeRowNeonView _neon;
        [SerializeField] private MaxStampView _maxStamp;
        [SerializeField] private MaxUpgradeButtonView _maxUpgradeButton;
        [Tooltip("마지막 칩이 꽂힌 뒤 도장이 내려오기까지.")]
        [SerializeField, Min(0f)] private float _stampDelaySeconds = 0.12f;
        [Header("소리 (비워 두면 내지 않는다)")]
        [SerializeField] private SfxData _chipSlapSfx;
        [SerializeField, Range(0f, 1f)] private float _chipSlapVolume = 1f;
        [SerializeField] private SfxData _levelTurnSfx;
        [SerializeField, Range(0f, 1f)] private float _levelTurnVolume = 0.6f;
        [SerializeField] private SfxData _maxStampSfx;
        [SerializeField, Range(0f, 1f)] private float _maxStampVolume = 1f;

        private ISfxPlayer _sfxPlayer;
        private UpgradeLook _look;
        private UpgradePropView _prop;
        private UpgradeQuote _quote;
        private UpgradeQuote _maxQuote;
        private UpgradeRowState? _shownState;
        private int _flyingChipCount;
        private bool _isHovered;
        private Tween _stampWaiting;

        // 두 번째 값이 true면 살 수 있는 만큼 한 번에 올린다.
        public event Action<UpgradeRowView, bool> OnPurchaseRequested;

        public event Action<UpgradeRowView, bool> OnHoverChanged;

        public event Action OnStamped;

        public UpgradeRow Upgrade { get; private set; }

        public Transform Chip
        {
            get { return _chip.Chip; }
        }

        public void Bind(UpgradeRow upgrade, UpgradeLook look, ISfxPlayer sfxPlayer, float idlePhase)
        {
            Upgrade = upgrade;
            _look = look;
            _sfxPlayer = sfxPlayer;
            _nameText.text = upgrade.Name;
            _shortDescriptionText.text = look == null ? string.Empty : look.DescribeShortly(upgrade);
            _levelBoard.ShowMaxLevel(upgrade.MaxLevel);
            _chip.Bind(idlePhase);
            if (look != null && look.PropPrefab != null)
            {
                _prop = Instantiate(look.PropPrefab, _propParent); // allow-instantiate: 화면을 만들 때 한 번만 만든다
            }

            _buyButton.onClick.AddListener(RequestPurchase);
            _unaffordablePress.OnUnaffordablePressed += _chip.Refuse;
            _maxUpgradeButton.OnPressed += RequestMaxPurchase;
            _maxUpgradeButton.OnUnaffordablePressed += _chip.Refuse;
            _maxUpgradeButton.OnHoverChanged += ShowPurchasePreview;
        }

        // 칩이 날아오는 동안에는 견적만 기억했다가 꽂힐 때 보여 준다. 모자라던 골드가 막 채워졌으면 true.
        public bool Render(UpgradeQuote quote, UpgradeQuote maxQuote)
        {
            _quote = quote;
            _maxQuote = maxQuote;
            _maxUpgradeButton.Render(maxQuote);
            _buyButton.interactable = quote.CanPurchase;
            _unaffordablePress.IsUnaffordable = !quote.IsMaxLevel && !quote.CanAfford;
            if (_flyingChipCount > 0 || _stampWaiting.IsActive())
            {
                return false;
            }

            bool hasBecomeAffordable = _shownState == UpgradeRowState.Unaffordable && quote.CanPurchase;
            ShowQuote();
            return hasBecomeAffordable;
        }

        public void WaitForChip()
        {
            _flyingChipCount++;
        }

        public void StopWaitingForChip()
        {
            _flyingChipCount = Mathf.Max(0, _flyingChipCount - 1);
        }

        public void LandChip(int purchasedLevel)
        {
            StopWaitingForChip();
            _chip.Slap();
            _neon.PlayLap();
            PlaySfx(_chipSlapSfx, _chipSlapVolume);
            if (purchasedLevel > _levelBoard.ShownLevel)
            {
                _levelBoard.TurnTo(purchasedLevel);
                PlaySfx(_levelTurnSfx, _levelTurnVolume);
            }

            ReactProp();
            if (_flyingChipCount > 0)
            {
                return;
            }

            if (_quote.IsMaxLevel && _shownState != UpgradeRowState.MaxLevel)
            {
                _stampWaiting?.Kill();
                _stampWaiting = DOVirtual.DelayedCall(_stampDelaySeconds, StampMax);
                return;
            }

            ShowQuote();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ShowHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ShowHovered(false);
        }

        // 화면이 꺼졌다 켜지면 연출 없이 지금 상태로 바로 보인다.
        private void OnEnable()
        {
            if (_shownState != null)
            {
                _neon.ReturnToRest();
                _chip.ReturnToRest();
                _shownState = null;
                ShowQuote();
            }
        }

        private void OnDisable()
        {
            _stampWaiting?.Kill();
            _flyingChipCount = 0;
            ShowHovered(false);
        }

        private void OnDestroy()
        {
            _buyButton.onClick.RemoveListener(RequestPurchase);
            _unaffordablePress.OnUnaffordablePressed -= _chip.Refuse;
            _maxUpgradeButton.OnPressed -= RequestMaxPurchase;
            _maxUpgradeButton.OnUnaffordablePressed -= _chip.Refuse;
            _maxUpgradeButton.OnHoverChanged -= ShowPurchasePreview;
        }

        private void RequestPurchase()
        {
            OnPurchaseRequested?.Invoke(this, false);
        }

        private void RequestMaxPurchase()
        {
            OnPurchaseRequested?.Invoke(this, true);
        }

        // MAX에 마우스를 올린 동안에는 한 번에 오를 레벨 수와 총비용을 미리 보여 준다.
        private void ShowPurchasePreview()
        {
            bool isMaxPreviewed = _maxUpgradeButton.IsHovered && _maxQuote.CanPurchase;
            if (isMaxPreviewed)
            {
                _levelBoard.PreviewRaise(_maxQuote.LevelCount);
            }
            else
            {
                _levelBoard.ShowMaxLevel(Upgrade.MaxLevel);
            }

            if (!_quote.IsMaxLevel)
            {
                _chip.ShowPrice(NumberFormatter.Format(isMaxPreviewed ? _maxQuote.Cost : _quote.Cost));
            }
        }

        private void ShowHovered(bool isHovered)
        {
            if (_isHovered == isHovered)
            {
                return;
            }

            _isHovered = isHovered;
            _chip.ShowHovered(isHovered);
            ShowPlate();
            OnHoverChanged?.Invoke(this, isHovered);
        }

        private void ShowQuote()
        {
            UpgradeRowState state = StateOf(_quote);
            if (_levelBoard.ShownLevel != _quote.Level || _shownState == null)
            {
                _levelBoard.ShowLevel(_quote.Level);
            }

            if (_shownState != state)
            {
                _shownState = state;
                _chip.ShowState(state);
                _maxStamp.Show(state == UpgradeRowState.MaxLevel);
                _maxUpgradeButton.gameObject.SetActive(state != UpgradeRowState.MaxLevel);
                ShowPlate();
            }

            ShowPurchasePreview();
        }

        private void ShowPlate()
        {
            bool isUnaffordable = _shownState == UpgradeRowState.Unaffordable;
            bool isLit = _isHovered && _shownState == UpgradeRowState.Affordable;
            _plate.sprite = isUnaffordable ? _unaffordablePlate : isLit ? _hoveredPlate : _affordablePlate;
            _nameText.color = isUnaffordable ? _unaffordableTextColor : _nameColor;
            _shortDescriptionText.color = isUnaffordable ? _unaffordableTextColor : _descriptionColor;
            _neon.ShowLit(isLit);
        }

        private void StampMax()
        {
            ShowQuote();
            _maxStamp.Stamp(ReportStamped);
        }

        private void ReportStamped()
        {
            PlaySfx(_maxStampSfx, _maxStampVolume);
            OnStamped?.Invoke();
        }

        private void ReactProp()
        {
            if (_prop != null)
            {
                _prop.React();
                PlaySfx(_look.ReactionSfx, _look.ReactionVolume);
            }
        }

        private void PlaySfx(SfxData sfx, float volumeScale)
        {
            if (sfx != null)
            {
                _sfxPlayer.PlaySfx(sfx, new SfxShape(volumeScale, 1f));
            }
        }

        private static UpgradeRowState StateOf(UpgradeQuote quote)
        {
            if (quote.IsMaxLevel)
            {
                return UpgradeRowState.MaxLevel;
            }

            return quote.CanAfford ? UpgradeRowState.Affordable : UpgradeRowState.Unaffordable;
        }
    }
}
