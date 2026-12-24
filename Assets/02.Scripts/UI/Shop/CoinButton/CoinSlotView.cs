using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼 옆 동전 투입구. 살 때 동전이 구멍으로 들어가고 산 개수가 튀어나온다. 골드가 모자라면 구멍이 빨갛게 켜진다.
    public sealed class CoinSlotView : MonoBehaviour
    {
        private const string CountPrefix = "+";

        [SerializeField] private Image _hole;
        [SerializeField] private Sprite _readyHoleSprite;
        [SerializeField] private Sprite _emptyHoleSprite;
        [SerializeField] private Graphic _arrow;
        [SerializeField] private Graphic _speedLines;
        [SerializeField] private Graphic _inLabel;
        [SerializeField] private TMP_Text _countText;
        [Tooltip("미리 만들어 둔 동전. 한 번에 들어가는 최대 개수이기도 하다.")]
        [SerializeField] private Image[] _coins;
        [Header("동전")]
        [SerializeField, Min(0.01f)] private float _coinTravelSeconds = 0.08f;
        [SerializeField, Min(0f)] private float _coinGapSeconds = 0.04f;
        [SerializeField] private float _coinStartX = -26f;
        [SerializeField] private float _coinEndX = 28f;
        [Header("산 개수")]
        [SerializeField, Min(1f)] private float _countPeakScale = 1.6f;
        [SerializeField, Min(0.01f)] private float _countPopSeconds = 0.14f;

        public void ShowState(CoinButtonState state)
        {
            bool isUnaffordable = state == CoinButtonState.Unaffordable;
            _hole.sprite = isUnaffordable ? _emptyHoleSprite : _readyHoleSprite;
            _arrow.enabled = state == CoinButtonState.Affordable;
            _speedLines.enabled = false;
            _inLabel.enabled = true;
            _countText.enabled = false;
            foreach (Image coin in _coins)
            {
                coin.enabled = false;
            }
        }

        public int CoinCountOf(int quantity)
        {
            return Mathf.Min(quantity, _coins.Length);
        }

        // 마지막 동전이 구멍에 닿는 때까지의 시간.
        public float InsertSecondsOf(int coinCount)
        {
            return ((coinCount - 1) * _coinGapSeconds) + _coinTravelSeconds;
        }

        public Sequence CreateInsert(int coinCount, TweenCallback coinStarted)
        {
            _arrow.enabled = false;
            _speedLines.enabled = true;
            Sequence inserting = DOTween.Sequence();
            for (int coinIndex = 0; coinIndex < coinCount; coinIndex++)
            {
                Image coin = _coins[coinIndex];
                float startSeconds = coinIndex * _coinGapSeconds;
                inserting.InsertCallback(startSeconds, () => coin.enabled = true);
                inserting.InsertCallback(startSeconds, coinStarted);
                inserting.Insert(startSeconds, ValueTween.Create(_coinStartX, _coinEndX, _coinTravelSeconds, x => MoveCoin(coin, x)).SetEase(Ease.InQuad));
                inserting.InsertCallback(startSeconds + _coinTravelSeconds, () => coin.enabled = false);
            }

            inserting.AppendCallback(() => _speedLines.enabled = false);
            return inserting;
        }

        public Tween CreateCountPop(int quantity)
        {
            return DOTween.Sequence()
                .AppendCallback(() => ShowCount(quantity))
                .Append(ValueTween.Create(_countPeakScale, 1f, _countPopSeconds, scale => _countText.rectTransform.localScale = Vector3.one * scale).SetEase(Ease.OutBack));
        }

        private void ShowCount(int quantity)
        {
            _inLabel.enabled = false;
            _countText.enabled = true;
            _countText.text = CountPrefix + quantity;
        }

        private static void MoveCoin(Image coin, float x)
        {
            coin.rectTransform.anchoredPosition = new Vector2(x, coin.rectTransform.anchoredPosition.y);
        }
    }
}
