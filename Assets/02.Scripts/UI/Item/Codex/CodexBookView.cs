using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도감 버튼의 책. 마우스가 닿으면 펼쳐지고 떠나면 덮인다. 누르면 책장이 한 번 더 넘어간다.
    public sealed class CodexBookView : ButtonReactionView
    {
        [SerializeField] private Image _book;
        [Tooltip("덮인 책, 책장이 넘어가는 책, 펼친 책 차례로.")]
        [SerializeField] private Sprite[] _frames;
        [SerializeField, Min(0.01f)] private float _turnSeconds = 0.16f;

        private float _openness;
        private Tween _turning;

        protected override void PlayRaise()
        {
            TurnTo(1f);
        }

        protected override void PlayLower()
        {
            TurnTo(0f);
        }

        protected override void PlayPress()
        {
            _openness = 0f;
            TurnTo(1f);
        }

        protected override void ReturnToRest()
        {
            _turning?.Kill();
            DrawBook(0f);
        }

        private void TurnTo(float openness)
        {
            _turning?.Kill();
            _turning = ValueTween.Create(_openness, openness, _turnSeconds, DrawBook).SetUpdate(true);
        }

        private void DrawBook(float openness)
        {
            _openness = openness;
            _book.sprite = _frames[Mathf.RoundToInt(openness * (_frames.Length - 1))];
        }
    }
}
