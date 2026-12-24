using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 칸 오른쪽의 가격 칩. 살 수 있으면 천천히 오르내리고, 마우스가 닿으면 떠오르고, 골드가 모자라면 회색으로 멈춰 있다.
    // 도트가 흐려지지 않게 그림 한 칸(_cellSize) 단위로만 움직인다.
    public sealed class UpgradeChipView : MonoBehaviour
    {
        private const float RestScale = 1f;
        private static readonly char[] UnitLetters = "eKMBTQSOND".ToCharArray();

        [SerializeField] private RectTransform _chip;
        [SerializeField] private Image _chipImage;
        [SerializeField] private Graphic _shadow;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private Sprite _affordableSprite;
        [SerializeField] private Sprite _raisedSprite;
        [SerializeField] private Sprite _unaffordableSprite;
        [SerializeField] private Color _affordablePriceColor = Color.yellow;
        [SerializeField] private Color _unaffordablePriceColor = Color.gray;
        [Tooltip("가격이 이보다 길면 숫자와 단위를 두 줄로 나눈다.")]
        [SerializeField, Min(1)] private int _singleLineLength = 4;
        [Header("움직임 (그림 칸 수)")]
        [SerializeField, Min(1f)] private float _cellSize = 2f;
        [SerializeField, Min(0f)] private float _idleCells = 1f;
        [SerializeField, Min(0.1f)] private float _idleSeconds = 1.2f;
        [SerializeField, Min(0f)] private float _raiseCells = 5f;
        [SerializeField, Min(0.01f)] private float _raiseSeconds = 0.08f;
        [Header("꽂힘")]
        [SerializeField, Min(0f)] private float _slapCells = 4f;
        [SerializeField, Min(0.01f)] private float _slapSeconds = 0.05f;
        [SerializeField, Min(1f)] private float _slapPeakScale = 1.14f;
        [SerializeField, Min(0.01f)] private float _slapSettleSeconds = 0.14f;
        [Header("골드 부족")]
        [SerializeField, Min(0f)] private float _refuseCells = 2f;
        [SerializeField, Min(1)] private int _refuseSwings = 2;
        [SerializeField, Min(0.01f)] private float _refuseStepSeconds = 0.04f;

        private Vector2 _restPosition;
        private float _idlePhase;
        private bool _isAffordable;
        private bool _isHovered;
        private float _raisedCells;
        private float _slapOffset;
        private float _refuseOffset;
        private Tween _raising;
        private Sequence _hitting;

        public Transform Chip
        {
            get { return _chip; }
        }

        private bool IsRaised
        {
            get { return _isHovered && _isAffordable; }
        }

        // idlePhase: 칸마다 오르내리는 시점을 어긋나게 하는 0~1 값.
        public void Bind(float idlePhase)
        {
            _idlePhase = idlePhase;
            _restPosition = _chip.anchoredPosition;
        }

        public void ShowPrice(string price)
        {
            _priceText.text = BreakBeforeUnit(price);
        }

        public void ShowState(UpgradeRowState state)
        {
            _isAffordable = state == UpgradeRowState.Affordable;
            _chip.gameObject.SetActive(state != UpgradeRowState.MaxLevel);
            _priceText.color = _isAffordable ? _affordablePriceColor : _unaffordablePriceColor;
            ShowRaise();
        }

        public void ShowHovered(bool isHovered)
        {
            _isHovered = isHovered;
            ShowRaise();
        }

        public void Slap()
        {
            RestartHit()
                .Append(ValueTween.Create(_slapCells, 0f, _slapSeconds, offset => _slapOffset = offset).SetEase(Ease.InQuad))
                .AppendCallback(() => _chip.localScale = Vector3.one * _slapPeakScale)
                .Append(_chip.DOScale(RestScale, _slapSettleSeconds).SetEase(Ease.OutBack));
        }

        public void Refuse()
        {
            RestartHit();
            for (int swing = 0; swing < _refuseSwings; swing++)
            {
                _hitting.AppendCallback(() => _refuseOffset = -_refuseCells)
                    .AppendInterval(_refuseStepSeconds)
                    .AppendCallback(() => _refuseOffset = _refuseCells)
                    .AppendInterval(_refuseStepSeconds);
            }

            _hitting.AppendCallback(() => _refuseOffset = 0f);
        }

        public void ReturnToRest()
        {
            _raising?.Kill();
            RestartHit().Kill();
            _isHovered = false;
            _raisedCells = 0f;
            ShowRaise();
            _raising?.Kill();
            PlaceChip();
        }

        private void LateUpdate()
        {
            PlaceChip();
        }

        private void PlaceChip()
        {
            float height = _raisedCells + _slapOffset + (IsRaised || !_isAffordable ? 0f : IdleHeight());
            var cells = new Vector2(Mathf.Round(_refuseOffset), Mathf.Round(height));
            _chip.anchoredPosition = _restPosition + (cells * _cellSize);
        }

        private float IdleHeight()
        {
            float wave = Mathf.Sin(((Time.unscaledTime / _idleSeconds) + _idlePhase) * Mathf.PI * 2f);
            return wave > 0f ? _idleCells : 0f;
        }

        private void ShowRaise()
        {
            _chipImage.sprite = !_isAffordable ? _unaffordableSprite : _isHovered ? _raisedSprite : _affordableSprite;
            _shadow.enabled = IsRaised;
            _raising?.Kill();
            _raising = ValueTween.Create(_raisedCells, IsRaised ? _raiseCells : 0f, _raiseSeconds, cells => _raisedCells = cells).SetUpdate(true);
        }

        private Sequence RestartHit()
        {
            _hitting?.Kill();
            _slapOffset = 0f;
            _refuseOffset = 0f;
            _chip.localScale = Vector3.one * RestScale;
            _hitting = DOTween.Sequence().SetUpdate(true);
            return _hitting;
        }

        private string BreakBeforeUnit(string price)
        {
            int unitStart = price.IndexOfAny(UnitLetters);
            return price.Length > _singleLineLength && unitStart > 0 ? price.Insert(unitStart, "\n") : price;
        }
    }
}
