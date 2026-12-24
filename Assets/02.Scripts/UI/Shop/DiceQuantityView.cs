using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 구매 수량을 자리마다 주사위 하나로 보여 준다. 눈이 없는 면이 0, 눈 아홉 개가 9다.
    public sealed class DiceQuantityView : MonoBehaviour
    {
        private const int DigitBase = 10;

        [Tooltip("왼쪽(십의 자리)부터 차례로.")]
        [SerializeField] private Image[] _digitDice;
        [Tooltip("눈 0개부터 9개까지 차례로.")]
        [SerializeField] private Sprite[] _pipSprites;

        public void ShowQuantity(int quantity)
        {
            int remainingDigits = quantity;
            for (int digitIndex = _digitDice.Length - 1; digitIndex >= 0; digitIndex--)
            {
                _digitDice[digitIndex].sprite = _pipSprites[remainingDigits % DigitBase];
                remainingDigits /= DigitBase;
            }
        }
    }
}
