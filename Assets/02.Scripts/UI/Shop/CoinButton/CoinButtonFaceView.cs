using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 버튼 윗면의 높이와 밝기. 마우스가 닿으면 떠오르고, 누르면 받침까지 내려갔다가 살짝 넘치게 올라온다.
    // 도트가 흐려지지 않게 그림 한 칸(_cellSize) 단위로만 움직인다.
    public sealed class CoinButtonFaceView : ButtonReactionView
    {
        private const int BrightnessSteps = 16;

        [SerializeField] private RectTransform _face;
        [SerializeField] private Image _faceImage;
        [Tooltip("윗면 위에 겹치는 밝은 그림. 투명도로 밝기를 조절한다.")]
        [SerializeField] private Image _litFace;
        [SerializeField] private Image _lip;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _labelShadow;
        [SerializeField] private Sprite _onFaceSprite;
        [SerializeField] private Sprite _offFaceSprite;
        [SerializeField] private Sprite _onLipSprite;
        [SerializeField] private Sprite _offLipSprite;
        [SerializeField] private Color _onLabelColor = Color.white;
        [SerializeField] private Color _onShadowColor = Color.black;
        [SerializeField] private Color _offLabelColor = Color.gray;
        [SerializeField] private Color _offShadowColor = Color.black;
        [Header("높이 (그림 칸 수)")]
        [SerializeField, Min(1f)] private float _cellSize = 2f;
        [SerializeField, Min(0f)] private float _hoverCells = 1f;
        [SerializeField, Min(0f)] private float _pressCells = 4f;
        [SerializeField, Min(0f)] private float _overshootCells = 1f;
        [SerializeField, Min(0f)] private float _refuseCells = 2f;
        [Header("시간")]
        [SerializeField, Min(0.01f)] private float _pressSeconds = 0.03f;
        [Tooltip("눌린 뒤 올라오기 시작하는 때.")]
        [SerializeField, Min(0.01f)] private float _releaseSeconds = 0.15f;
        [SerializeField, Min(0.01f)] private float _riseSeconds = 0.05f;
        [SerializeField, Min(0.01f)] private float _settleSeconds = 0.05f;
        [SerializeField, Min(0.01f)] private float _refuseStepSeconds = 0.04f;
        [SerializeField, Min(1)] private int _refuseSwings = 2;
        [Header("밝기")]
        [SerializeField, Min(0.1f)] private float _breathSeconds = 1.5f;
        [SerializeField, Range(0f, 1f)] private float _breathBrightness = 0.22f;
        [SerializeField, Range(0f, 1f)] private float _hoverBrightness = 0.45f;

        private Vector2 _restPosition;
        private bool _isRestKnown;
        private bool _isOn;
        private bool _isHovered;
        private bool _isFlaring;
        private float _pressOffset;
        private float _refuseOffset;
        private Sequence _moving;

        public void ShowOn(bool isOn)
        {
            _isOn = isOn;
            _isFlaring = false;
            _faceImage.sprite = isOn ? _onFaceSprite : _offFaceSprite;
            _lip.sprite = isOn ? _onLipSprite : _offLipSprite;
            _label.color = isOn ? _onLabelColor : _offLabelColor;
            _labelShadow.color = isOn ? _onShadowColor : _offShadowColor;
        }

        // 산 순간. 다음 ShowOn까지 가장 밝은 채로 남는다.
        public void Flare()
        {
            ShowOn(true);
            _isFlaring = true;
            PlayPress();
        }

        public void Refuse()
        {
            RestartMove();
            for (int swing = 0; swing < _refuseSwings; swing++)
            {
                _moving.AppendCallback(() => _refuseOffset = -_refuseCells)
                    .AppendInterval(_refuseStepSeconds)
                    .AppendCallback(() => _refuseOffset = _refuseCells)
                    .AppendInterval(_refuseStepSeconds);
            }

            _moving.AppendCallback(() => _refuseOffset = 0f);
        }

        protected override void PlayRaise()
        {
            _isHovered = true;
        }

        protected override void PlayLower()
        {
            _isHovered = false;
        }

        protected override void PlayPress()
        {
            RestartMove()
                .Append(MovePress(0f, -_pressCells, _pressSeconds))
                .AppendInterval(Mathf.Max(0f, _releaseSeconds - _pressSeconds))
                .Append(MovePress(-_pressCells, _overshootCells, _riseSeconds))
                .Append(MovePress(_overshootCells, 0f, _settleSeconds));
        }

        protected override void ReturnToRest()
        {
            if (!_isRestKnown)
            {
                _restPosition = _face.anchoredPosition;
                _isRestKnown = true;
            }

            _moving?.Kill();
            _isHovered = false;
            _pressOffset = 0f;
            _refuseOffset = 0f;
            PlaceFace();
        }

        private void LateUpdate()
        {
            PlaceFace();
            float brightness = Mathf.Round(CurrentBrightness() * BrightnessSteps) / BrightnessSteps;
            _litFace.canvasRenderer.SetAlpha(brightness);
        }

        private float CurrentBrightness()
        {
            if (!_isOn)
            {
                return 0f;
            }

            if (_isFlaring)
            {
                return 1f;
            }

            float breath = 0.5f - (0.5f * Mathf.Cos(Time.unscaledTime / _breathSeconds * Mathf.PI * 2f));
            return _isHovered ? _hoverBrightness : breath * _breathBrightness;
        }

        private void PlaceFace()
        {
            float hover = _isHovered && _isOn ? _hoverCells : 0f;
            var cells = new Vector2(Mathf.Round(_refuseOffset), Mathf.Round(_pressOffset + hover));
            _face.anchoredPosition = _restPosition + (cells * _cellSize);
        }

        private Tween MovePress(float from, float to, float seconds)
        {
            return ValueTween.Create(from, to, seconds, offset => _pressOffset = offset);
        }

        private Sequence RestartMove()
        {
            _moving?.Kill();
            _pressOffset = 0f;
            _refuseOffset = 0f;
            _moving = DOTween.Sequence().SetUpdate(true);
            return _moving;
        }
    }
}
