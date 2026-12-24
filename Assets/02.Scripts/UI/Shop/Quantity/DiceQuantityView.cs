using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 구매 수량을 자리마다 도미노 패 한 장(세그먼트 숫자)으로 보여 준다.
    public sealed class DiceQuantityView : MonoBehaviour
    {
        private const int DigitBase = 10;

        [Tooltip("왼쪽(십의 자리)부터 차례로.")]
        [SerializeField] private Image[] _digitDominoes;
        [Tooltip("숫자 0부터 9까지 차례로.")]
        [SerializeField] private Sprite[] _digitSprites;

        private Tween _countingUp;
        private int _quantity;

        // 골드가 바뀔 때마다 같은 수량으로 다시 불린다. 숫자가 올라가는 도중이면 끊지 않는다.
        public void ShowQuantity(int quantity)
        {
            bool isCountingToQuantity = _countingUp.IsActive() && quantity == _quantity;
            if (isCountingToQuantity)
            {
                return;
            }

            _countingUp?.Kill();
            _quantity = quantity;
            DrawDigits(quantity);
        }

        public void CountUp(int fromQuantity, int toQuantity, float seconds)
        {
            _countingUp?.Kill();
            _quantity = toQuantity;
            _countingUp = ValueTween.Create(fromQuantity, toQuantity, seconds, quantity => DrawDigits(Mathf.RoundToInt(quantity)))
                .SetEase(Ease.OutCubic)
                .SetUpdate(true);
        }

        private void OnDisable()
        {
            _countingUp?.Kill();
            DrawDigits(_quantity);
        }

        private void DrawDigits(int quantity)
        {
            int remainingDigits = quantity;
            for (int digitIndex = _digitDominoes.Length - 1; digitIndex >= 0; digitIndex--)
            {
                _digitDominoes[digitIndex].sprite = _digitSprites[remainingDigits % DigitBase];
                remainingDigits /= DigitBase;
            }
        }
    }
}
