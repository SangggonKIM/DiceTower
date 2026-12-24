using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 탁구 점수판의 숫자 카드 한 칸. 앞장이 고리를 축으로 위로 넘어가면 뒤에 있던 새 숫자가 드러난다.
    public sealed class FlipCardView : MonoBehaviour
    {
        private const int BlankCardIndex = 10;
        private const float LiftRatio = 0.4f;
        private const float RiseRatio = 0.3f;
        private const float RaisedHeight = -0.45f;

        [SerializeField] private RectTransform _body;
        [Tooltip("뒤에 남아 새 숫자를 보여 주는 카드.")]
        [SerializeField] private Image _restingCard;
        [Tooltip("위로 넘어가는 앞장. 피벗이 고리 위치(위쪽 가운데)여야 한다.")]
        [SerializeField] private Image _turningCard;
        [SerializeField] private Image _flash;
        [Tooltip("숫자 0부터 9까지, 마지막은 빈 카드.")]
        [SerializeField] private Sprite[] _cardSprites;

        private int _shownCardIndex = BlankCardIndex;

        public static int CardIndexOfBlank
        {
            get { return BlankCardIndex; }
        }

        public void ShowCard(int cardIndex)
        {
            _shownCardIndex = cardIndex;
            _restingCard.sprite = _cardSprites[cardIndex];
            _turningCard.enabled = false;
            _body.localScale = Vector3.one;
            _body.localRotation = Quaternion.identity;
            ShowFlash(0f);
        }

        public Sequence CreateTurn(int cardIndex, float seconds)
        {
            float liftSeconds = seconds * LiftRatio;
            float riseSeconds = seconds * RiseRatio;
            return DOTween.Sequence()
                .AppendCallback(() => BeginTurn(cardIndex))
                .Append(ValueTween.Create(1f, 0f, liftSeconds, SetTurningHeight).SetEase(Ease.InQuad))
                .AppendCallback(() => _turningCard.sprite = _cardSprites[BlankCardIndex])
                .Append(ValueTween.Create(0f, RaisedHeight, riseSeconds, SetTurningHeight).SetEase(Ease.OutQuad))
                .Append(ValueTween.Create(RaisedHeight, 0f, seconds - liftSeconds - riseSeconds, SetTurningHeight).SetEase(Ease.InQuad))
                .AppendCallback(() => _turningCard.enabled = false);
        }

        // 마지막 숫자가 드러난 뒤 고리에 매달린 채 띠용 하고 출렁인다.
        public Sequence CreateBounce(DiceArrivalTier tier, float tiltDegrees)
        {
            return DOTween.Sequence()
                .Join(ScalePulse.PlayBounce(_body, 1f, tier.PeakScale, tier.BounceSeconds))
                .Join(_body.DOPunchRotation(new Vector3(0f, 0f, tiltDegrees), tier.BounceSeconds, 6, 0.6f))
                .Join(ValueTween.Create(tier.FlashAlpha, 0f, tier.BounceSeconds, ShowFlash).SetEase(Ease.OutQuad));
        }

        private void BeginTurn(int cardIndex)
        {
            _turningCard.sprite = _cardSprites[_shownCardIndex];
            _turningCard.enabled = true;
            SetTurningHeight(1f);
            _shownCardIndex = cardIndex;
            _restingCard.sprite = _cardSprites[cardIndex];
        }

        private void SetTurningHeight(float height)
        {
            _turningCard.rectTransform.localScale = new Vector3(1f, height, 1f);
        }

        private void ShowFlash(float alpha)
        {
            _flash.enabled = alpha > 0f;
            Color color = _flash.color;
            color.a = alpha;
            _flash.color = color;
        }
    }
}
