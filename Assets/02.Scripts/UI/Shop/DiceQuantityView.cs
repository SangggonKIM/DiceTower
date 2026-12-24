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

        public void ShowQuantity(int quantity)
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
