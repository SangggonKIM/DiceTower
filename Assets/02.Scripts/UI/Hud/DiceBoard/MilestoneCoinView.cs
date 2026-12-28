using DG.Tweening;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 지금 마일스톤 배수가 적힌 금화. 상자에서 튀어나와 벨트에 떨어지고, 가끔 한 바퀴 돌며 반짝인다.
    public sealed class MilestoneCoinView : MonoBehaviour
    {
        private const string MultiplierPrefix = "x";
        private const float LandingSquashSeconds = 0.55f;

        [SerializeField] private RectTransform _root;
        [Tooltip("바닥을 축으로 눌리도록 피벗을 아래 가운데로 둔다.")]
        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _image;
        [Tooltip("정면부터 반 바퀴까지 차례로.")]
        [SerializeField] private Sprite[] _halfTurnSprites;
        [SerializeField] private TMP_Text _multiplierText;
        [SerializeField] private OneShotFlipbookView _sparkle;
        [SerializeField, Min(0f)] private float _jumpHeight = 74f;
        [SerializeField, Min(1)] private int _jumpHalfTurns = 6;
        [SerializeField, Min(0.1f)] private float _idleHalfTurnSeconds = 0.5f;
        [SerializeField, Min(0f)] private float _idleRestSeconds = 2.4f;

        private Sequence _idle;

        public void Show(double multiplier, Vector2 position)
        {
            Appear(multiplier, position);
            StartIdle();
        }

        public void ChangeMultiplier(double multiplier)
        {
            _multiplierText.text = MultiplierPrefix + NumberFormatter.FormatMultiplier(multiplier);
        }

        public void Hide()
        {
            _idle?.Kill();
            _sparkle.Hide();
            _root.gameObject.SetActive(false);
        }

        public Sequence CreateDrop(double multiplier, Vector2 fromPosition, Vector2 toPosition, float seconds)
        {
            return DOTween.Sequence()
                .AppendCallback(() => Appear(multiplier, fromPosition))
                .Append(ValueTween.Create(0f, 1f, seconds, progress => MoveAlongJump(fromPosition, toPosition, progress)))
                .Join(ValueTween.Create(0f, _jumpHalfTurns, seconds, ShowTurn).SetEase(Ease.OutQuad))
                .Join(_root.DOScale(1f, seconds * 0.4f).From(0.4f).SetEase(Ease.OutBack))
                .Append(_body.DOPunchScale(new Vector3(0.22f, -0.28f, 0f), LandingSquashSeconds, 5, 0.6f))
                .Join(_sparkle.CreatePlayTween())
                .AppendCallback(StartIdle);
        }

        private void OnDisable()
        {
            _idle?.Kill();
        }

        private void Appear(double multiplier, Vector2 position)
        {
            _idle?.Kill();
            _root.gameObject.SetActive(true);
            _root.anchoredPosition = position;
            _root.localScale = Vector3.one;
            _body.localScale = Vector3.one;
            ChangeMultiplier(multiplier);
            ShowTurn(0f);
        }

        private void MoveAlongJump(Vector2 fromPosition, Vector2 toPosition, float progress)
        {
            float height = 4f * progress * (1f - progress) * _jumpHeight;
            _root.anchoredPosition = Vector2.Lerp(fromPosition, toPosition, progress) + (Vector2.up * height);
        }

        private void StartIdle()
        {
            _idle?.Kill();
            _idle = DOTween.Sequence()
                .SetUpdate(true)
                .AppendInterval(_idleRestSeconds)
                .Append(ValueTween.Create(0f, 2f, _idleHalfTurnSeconds * 2f, ShowTurn).SetEase(Ease.InOutSine))
                .Join(_body.DOPunchAnchorPos(Vector2.up * 6f, _idleHalfTurnSeconds * 2f, 1, 0f))
                .Append(_sparkle.CreatePlayTween())
                .SetLoops(-1);
        }

        // 글자는 동전 폭에 맞춰 함께 좁아진다. 뒷면에도 같은 배수가 있어서 거꾸로 뒤집지 않는다.
        private void ShowTurn(float halfTurns)
        {
            float progress = Mathf.Repeat(halfTurns, 1f);
            _image.sprite = _halfTurnSprites[Mathf.RoundToInt(progress * _halfTurnSprites.Length) % _halfTurnSprites.Length];
            _multiplierText.rectTransform.localScale = new Vector3(Mathf.Abs(Mathf.Cos(progress * Mathf.PI)), 1f, 1f);
        }
    }
}
