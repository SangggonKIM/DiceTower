using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 주사위로 쌓은 제목 글자 하나. 글자가 떠오를수록 테이블에 남은 그림자가 멀어진다.
    public sealed class TitleLetterView : MonoBehaviour
    {
        [SerializeField] private RectTransform _letter;
        [SerializeField] private Image _letterImage;
        [SerializeField] private Image _glowImage;
        [SerializeField] private RectTransform _shadow;
        [SerializeField] private Image _shadowImage;
        [SerializeField] private OneShotFlipbookView[] _puffs;
        [SerializeField] private OneShotFlipbookView[] _stars;
        [SerializeField] private Vector2 _shadowOffset = new Vector2(24f, -39f);
        [SerializeField] private float _shadowDrift = 0.6f;
        [SerializeField] private float _floatHeight = 12f;
        [SerializeField] private float _floatSeconds = 2.6f;
        [SerializeField, Range(0f, 1f)] private float _floatPhase;
        [SerializeField] private float _smokeCoverSeconds = 0.12f;
        [SerializeField] private float _popHeight = 78f;
        [SerializeField] private float _popSeconds = 0.8f;
        [SerializeField] private float _starInterval = 0.09f;

        private Vector2 _restPosition;
        private Tween _floatTween;
        private float _floatOffset;
        private float _popOffset;

        private void Awake()
        {
            _restPosition = _letter.anchoredPosition;
            _floatTween = ValueTween.Create(0f, 1f, _floatSeconds, Float).SetLoops(-1);
            _floatTween.Goto(_floatPhase * _floatSeconds, true);
        }

        private void OnDestroy()
        {
            _floatTween.Kill();
        }

        public Sequence CreateVanishSequence()
        {
            Sequence sequence = CreateSmokeSequence();
            sequence.InsertCallback(_smokeCoverSeconds, () => SetVisible(false));
            return sequence;
        }

        public Sequence CreateAppearSequence()
        {
            Sequence sequence = CreateSmokeSequence();
            sequence.InsertCallback(_smokeCoverSeconds, () => SetVisible(true));
            sequence.Insert(_smokeCoverSeconds, ValueTween.Create(1f, 0f, _popSeconds, Pop).SetEase(Ease.OutBounce));
            for (int starIndex = 0; starIndex < _stars.Length; starIndex++)
            {
                sequence.Insert(_smokeCoverSeconds + (starIndex + 1) * _starInterval, _stars[starIndex].CreatePlayTween());
            }

            return sequence;
        }

        private Sequence CreateSmokeSequence()
        {
            Sequence sequence = DOTween.Sequence();
            foreach (OneShotFlipbookView puff in _puffs)
            {
                sequence.Insert(0f, puff.CreatePlayTween());
            }

            return sequence;
        }

        private void Float(float progress)
        {
            _floatOffset = Mathf.Sin(progress * Mathf.PI * 2f) * _floatHeight;
            Place();
        }

        private void Pop(float remainingHeight)
        {
            _popOffset = remainingHeight * _popHeight;
            Place();
        }

        private void Place()
        {
            float height = _floatOffset + _popOffset;
            _letter.anchoredPosition = PixelGrid.Snap(_restPosition + Vector2.up * height);
            _shadow.anchoredPosition = PixelGrid.Snap(_restPosition + _shadowOffset + new Vector2(height, -height) * _shadowDrift);
        }

        private void SetVisible(bool isVisible)
        {
            _letterImage.enabled = isVisible;
            _glowImage.enabled = isVisible;
            _shadowImage.enabled = isVisible;
        }
    }
}
