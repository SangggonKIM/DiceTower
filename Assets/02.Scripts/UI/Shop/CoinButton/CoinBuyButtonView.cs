using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 동전을 넣어 사는 아케이드 버튼 한 대. 살 수 있음·골드 부족·다 삼을 보여 주고, 산 순간의 연출을 순서대로 이어 준다.
    // 연출은 보여 주기만 하고 입력을 막지 않는다. 도중에 다시 사면 처음부터 다시 보여 준다.
    public sealed class CoinBuyButtonView : MonoBehaviour
    {
        [SerializeField] private CoinButtonFaceView _face;
        [SerializeField] private CoinSlotView _coinSlot;
        [SerializeField] private BulbShowView _bulbs;
        [SerializeField] private ReelNumberView _price;
        [SerializeField] private UnaffordablePress _unaffordablePress;
        [SerializeField] private TMP_Text _messageText;
        [Header("전광판")]
        [SerializeField] private string _priceLabel = "가격";
        [SerializeField] private string _insertCoinLabel = "INSERT COIN";
        [SerializeField, Min(0.1f)] private float _insertCoinBlinkSeconds = 0.6f;
        [SerializeField] private Color _priceLabelColor = new Color(0.85f, 0.56f, 0.2f);
        [SerializeField] private Color _priceColor = new Color(1f, 0.82f, 0.35f);
        [SerializeField] private Color _insertCoinColor = new Color(1f, 0.38f, 0.38f);
        [SerializeField] private Color _unaffordablePriceColor = new Color(0.75f, 0.2f, 0.25f);
        [Header("산 순간")]
        [SerializeField, Min(0f)] private float _bulbsOnSeconds = 0.08f;
        [SerializeField, Min(0f)] private float _priceRollStartSeconds = 0.15f;
        [SerializeField, Min(0.01f)] private float _priceRollSeconds = 0.2f;
        [SerializeField, Min(0)] private int _bulkFlashCount = 2;
        [Tooltip("번쩍임이 끝난 뒤 평소 모습으로 돌아가기까지.")]
        [SerializeField, Min(0f)] private float _bulkFlashSeconds = 0.24f;
        [Header("소리 (비워 두면 내지 않는다)")]
        [SerializeField] private SfxData _coinInsertSfx;
        [SerializeField, Range(0f, 1f)] private float _coinInsertVolume = 1f;
        [SerializeField] private SfxData _priceRollSfx;
        [SerializeField, Range(0f, 1f)] private float _priceRollVolume = 0.6f;
        [SerializeField] private SfxData _becameAffordableSfx;
        [SerializeField, Range(0f, 1f)] private float _becameAffordableVolume = 0.4f;

        private ISfxPlayer _sfxPlayer;
        private CoinButtonState _state;
        private CoinButtonState? _shownState;
        private string _priceText = string.Empty;
        private Sequence _purchasing;
        private Sequence _blinking;

        public string PriceText
        {
            get { return _priceText; }
        }

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        // 산 순간의 연출이 흐르는 동안에는 상태만 기억했다가 연출이 끝나면 보여 준다.
        public void Render(CoinButtonState state, string price)
        {
            _state = state;
            _unaffordablePress.IsUnaffordable = state == CoinButtonState.Unaffordable;
            if (price != _priceText)
            {
                _priceText = price;
                _price.Show(price);
            }

            if (_shownState != state && !_purchasing.IsActive())
            {
                bool hasBecomeAffordable = _shownState == CoinButtonState.Unaffordable && state == CoinButtonState.Affordable;
                ShowState();
                if (hasBecomeAffordable)
                {
                    _bulbs.SweepOnThenChase();
                    PlaySfx(_becameAffordableSfx, _becameAffordableVolume);
                }
            }
        }

        // 산 뒤에 부른다. previousPrice: 사기 전에 보이던 가격.
        public void PlayPurchase(int quantity, string previousPrice)
        {
            _purchasing?.Kill();
            ShowParts(CoinButtonState.Affordable);
            _face.Flare();
            _price.Show(previousPrice);

            int coinCount = _coinSlot.CoinCountOf(quantity);
            float endSeconds = _priceRollStartSeconds + _priceRollSeconds;
            _purchasing = DOTween.Sequence().SetUpdate(true)
                .Insert(0f, _coinSlot.CreateInsert(coinCount, () => PlaySfx(_coinInsertSfx, _coinInsertVolume)))
                .InsertCallback(_bulbsOnSeconds, _bulbs.TurnOn)
                .Insert(_bulbsOnSeconds, _coinSlot.CreateCountPop(quantity))
                .InsertCallback(_priceRollStartSeconds, () => RollPrice(previousPrice));
            if (coinCount > 1)
            {
                float insertedSeconds = Mathf.Max(_bulbsOnSeconds, _coinSlot.InsertSecondsOf(coinCount));
                _purchasing.InsertCallback(insertedSeconds, () => _bulbs.Flash(_bulkFlashCount));
                endSeconds = Mathf.Max(endSeconds, insertedSeconds + _bulkFlashSeconds);
            }

            _purchasing.InsertCallback(endSeconds, ShowState);
        }

        private void OnEnable()
        {
            _unaffordablePress.OnUnaffordablePressed += Refuse;
        }

        // 화면이 꺼졌다 켜지면 연출 없이 지금 상태로 바로 보인다.
        private void OnDisable()
        {
            _unaffordablePress.OnUnaffordablePressed -= Refuse;
            _purchasing?.Kill();
            _blinking?.Kill();
            _shownState = null;
        }

        private void Refuse()
        {
            if (_purchasing.IsActive())
            {
                _purchasing.Kill();
                _price.Show(_priceText);
                ShowState();
            }

            _face.Refuse();
        }

        private void RollPrice(string previousPrice)
        {
            _price.Roll(previousPrice, _priceText, _priceRollSeconds);
            PlaySfx(_priceRollSfx, _priceRollVolume);
        }

        private void ShowState()
        {
            _shownState = _state;
            ShowParts(_state);
            if (_state == CoinButtonState.Affordable)
            {
                _bulbs.Chase();
            }
            else
            {
                _bulbs.TurnOff();
            }

            if (_state == CoinButtonState.Unaffordable)
            {
                BlinkInsertCoin();
            }
        }

        private void ShowParts(CoinButtonState state)
        {
            bool isUnaffordable = state == CoinButtonState.Unaffordable;
            _face.ShowOn(state == CoinButtonState.Affordable);
            _coinSlot.ShowState(state);
            _price.ChangeColor(isUnaffordable ? _unaffordablePriceColor : _priceColor);
            _blinking?.Kill();
            _messageText.enabled = true;
            _messageText.text = isUnaffordable ? _insertCoinLabel : _priceLabel;
            _messageText.color = isUnaffordable ? _insertCoinColor : _priceLabelColor;
        }

        private void BlinkInsertCoin()
        {
            _blinking = DOTween.Sequence().SetUpdate(true)
                .AppendInterval(_insertCoinBlinkSeconds)
                .AppendCallback(() => _messageText.enabled = false)
                .AppendInterval(_insertCoinBlinkSeconds)
                .AppendCallback(() => _messageText.enabled = true)
                .SetLoops(-1);
        }

        private void PlaySfx(SfxData sfx, float volumeScale)
        {
            if (sfx != null)
            {
                _sfxPlayer.PlaySfx(sfx, new SfxShape(volumeScale, 1f));
            }
        }
    }
}
