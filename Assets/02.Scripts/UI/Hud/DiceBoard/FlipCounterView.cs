using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 카드 여러 장으로 된 숫자. 크게 바뀌면 중간 숫자를 거치며 카드가 여러 번 넘어간다.
    public sealed class FlipCounterView : MonoBehaviour
    {
        private const int DigitBase = 10;
        private const float TiltDegreesPerScale = 40f;

        [Tooltip("왼쪽(큰 자리)부터 차례로.")]
        [SerializeField] private FlipCardView[] _cards;

        private int _number;

        public void ShowNumber(int number)
        {
            _number = number;
            for (int cardOrder = 0; cardOrder < _cards.Length; cardOrder++)
            {
                _cards[cardOrder].ShowCard(CardIndexAt(number, cardOrder));
            }
        }

        // 카드가 다 넘어가 새 숫자가 드러나기까지의 시간. 그 뒤 출렁임은 빼고 센다.
        public float CountSecondsTo(int targetNumber, DiceArrivalTier tier)
        {
            return FlipCountTo(targetNumber, tier) * tier.FlipSeconds;
        }

        // onFlip: (몇 번째로 넘어가는지, 모두 몇 번 넘어가는지)
        public Sequence CreateCount(int targetNumber, DiceArrivalTier tier, Action<int, int> onFlip = null)
        {
            int startNumber = _number;
            int flipCount = FlipCountTo(targetNumber, tier);
            _number = targetNumber;
            Sequence counting = DOTween.Sequence();
            for (int flipOrder = 0; flipOrder < flipCount; flipOrder++)
            {
                int shownNumber = Mathf.RoundToInt(Mathf.Lerp(startNumber, targetNumber, (flipOrder + 1f) / flipCount));
                int order = flipOrder;
                float startTime = flipOrder * tier.FlipSeconds;
                counting.InsertCallback(startTime, () => onFlip?.Invoke(order, flipCount));
                counting.Insert(startTime, CreateFlip(PreviousNumberOf(startNumber, targetNumber, flipOrder, flipCount), shownNumber, tier.FlipSeconds));
            }

            for (int cardOrder = 0; cardOrder < _cards.Length; cardOrder++)
            {
                if (CardIndexAt(startNumber, cardOrder) != CardIndexAt(targetNumber, cardOrder))
                {
                    float tilt = (tier.PeakScale - 1f) * TiltDegreesPerScale * (cardOrder % 2 == 0 ? 1f : -1f);
                    counting.Insert(Mathf.Max(0, flipCount - 1) * tier.FlipSeconds, _cards[cardOrder].CreateBounce(tier, tilt));
                }
            }

            return counting;
        }

        private int FlipCountTo(int targetNumber, DiceArrivalTier tier)
        {
            return Mathf.Min(tier.FlipCount, Mathf.Abs(targetNumber - _number));
        }

        private Sequence CreateFlip(int fromNumber, int toNumber, float seconds)
        {
            Sequence flip = DOTween.Sequence();
            for (int cardOrder = 0; cardOrder < _cards.Length; cardOrder++)
            {
                int cardIndex = CardIndexAt(toNumber, cardOrder);
                if (cardIndex != CardIndexAt(fromNumber, cardOrder))
                {
                    flip.Join(_cards[cardOrder].CreateTurn(cardIndex, seconds));
                }
            }

            return flip;
        }

        private static int PreviousNumberOf(int startNumber, int targetNumber, int flipOrder, int flipCount)
        {
            return Mathf.RoundToInt(Mathf.Lerp(startNumber, targetNumber, (float)flipOrder / flipCount));
        }

        // 쓰지 않는 큰 자리는 0 대신 빈 카드로 둔다.
        private int CardIndexAt(int number, int cardOrder)
        {
            int placeFromRight = _cards.Length - 1 - cardOrder;
            int remainingDigits = number;
            for (int place = 0; place < placeFromRight; place++)
            {
                remainingDigits /= DigitBase;
            }

            return remainingDigits == 0 && placeFromRight > 0 ? FlipCardView.CardIndexOfBlank : remainingDigits % DigitBase;
        }
    }
}
