using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    public sealed class RepeatingFlipbookView : MonoBehaviour
    {
        [SerializeField] private OneShotFlipbookView _flipbook;
        [Tooltip("여러 개를 나란히 둘 때 서로 엇갈리게 하는 첫 대기 시간.")]
        [SerializeField] private float _firstDelay = 0.8f;
        [SerializeField] private float _restSeconds = 2.6f;

        private Sequence _sequence;

        private void OnEnable()
        {
            PlayAfter(_firstDelay);
        }

        private void OnDisable()
        {
            _sequence.Kill();
            _flipbook.Hide();
        }

        private void PlayAfter(float delay)
        {
            _sequence = DOTween.Sequence()
                .AppendInterval(delay)
                .Append(_flipbook.CreatePlayTween())
                .OnComplete(() => PlayAfter(_restSeconds));
        }
    }
}
