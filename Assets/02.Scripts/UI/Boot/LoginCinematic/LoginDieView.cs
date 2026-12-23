using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class LoginDieView : MonoBehaviour
    {
        private const float FirstLanding = 0.56f;
        private const float SecondLanding = 0.82f;
        private const float SecondBounceRatio = 0.3f;
        private const float LastBounceRatio = 0.08f;

        private const float GlowSteps = 6f;

        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _bodyImage;
        [SerializeField] private Image _glowImage;
        [SerializeField] private RectTransform _shadow;
        [SerializeField] private Image _shadowImage;
        [SerializeField] private Vector2 _shadowOffset = new Vector2(9f, -24f);
        [SerializeField] private LitDiceSprite[] _pipSprites;
        [SerializeField] private LitDiceSprite[] _tumbleSprites;
        [SerializeField] private LitDiceSprite[] _digitSprites;
        [SerializeField] private LitDiceSprite _luckySevenSprite;
        [SerializeField] private float _tumbleFramesPerSecond = 24f;
        [SerializeField] private float _glowPulseSeconds = 1.6f;
        [SerializeField] private float _dimmestGlow = 0.45f;

        private Vector2 _restPosition;
        private int _tumbleOffset;
        private float _glowPhase;

        private void Awake()
        {
            _restPosition = _body.anchoredPosition;
            _tumbleOffset = Random.Range(0, _tumbleSprites.Length);
            _glowPhase = Random.value;
            Hide();
        }

        private void Update()
        {
            float wave = 0.5f + 0.5f * Mathf.Sin((Time.unscaledTime / _glowPulseSeconds + _glowPhase) * Mathf.PI * 2f);
            float brightness = Mathf.Round(Mathf.Lerp(_dimmestGlow, 1f, wave) * GlowSteps) / GlowSteps;
            _glowImage.color = new Color(1f, 1f, 1f, brightness);
        }

        public Tween CreateDropTween(Vector2 startPosition, float dropHeight, float duration)
        {
            LitDiceSprite landedSprite = PickRandomPipSprite();
            return ValueTween.Create(0f, 1f, duration, progress => FollowDrop(startPosition, dropHeight, duration, progress, landedSprite))
                .OnStart(() => SetVisible(true));
        }

        public Tween CreateHopTween(float hopHeight, float duration)
        {
            return ValueTween.Create(0f, 1f, duration, progress => Place(_restPosition, hopHeight * Arc(progress)));
        }

        public Tween CreateShudderTween(float width, float swings, float duration)
        {
            return ValueTween.Create(0f, 1f, duration, progress =>
            {
                float offset = Mathf.Sin(progress * swings * Mathf.PI * 2f) * width * (1f - progress);
                Place(_restPosition + Vector2.right * offset, 0f);
            });
        }

        public void ShowDigit(int digit)
        {
            Show(_digitSprites[digit]);
        }

        public void ShowLuckySeven()
        {
            Show(_luckySevenSprite);
        }

        public void ShowRandomPips()
        {
            Show(PickRandomPipSprite());
        }

        public void Hide()
        {
            SetVisible(false);
        }

        private void Show(LitDiceSprite sprite)
        {
            _bodyImage.sprite = sprite.Body;
            _glowImage.sprite = sprite.Glow;
        }

        private void FollowDrop(Vector2 startPosition, float dropHeight, float duration, float progress, LitDiceSprite landedSprite)
        {
            float slide = 1f - (1f - progress) * (1f - progress);
            Place(Vector2.Lerp(startPosition, _restPosition, slide), dropHeight * BounceHeight(progress));

            bool isTumbling = progress < SecondLanding;
            int tumbleIndex = (_tumbleOffset + (int)(progress * duration * _tumbleFramesPerSecond)) % _tumbleSprites.Length;
            Show(isTumbling ? _tumbleSprites[tumbleIndex] : landedSprite);
        }

        private void Place(Vector2 groundPosition, float height)
        {
            _body.anchoredPosition = PixelGrid.Snap(groundPosition + Vector2.up * height);
            _shadow.anchoredPosition = PixelGrid.Snap(groundPosition + _shadowOffset);
        }

        private void SetVisible(bool isVisible)
        {
            _bodyImage.enabled = isVisible;
            _glowImage.enabled = isVisible;
            _shadowImage.enabled = isVisible;
        }

        private LitDiceSprite PickRandomPipSprite()
        {
            return _pipSprites[Random.Range(0, _pipSprites.Length)];
        }

        private static float BounceHeight(float progress)
        {
            if (progress < FirstLanding)
            {
                return Arc(progress / FirstLanding);
            }

            if (progress < SecondLanding)
            {
                return SecondBounceRatio * Arc((progress - FirstLanding) / (SecondLanding - FirstLanding));
            }

            return LastBounceRatio * Arc((progress - SecondLanding) / (1f - SecondLanding));
        }

        private static float Arc(float progress)
        {
            return 4f * progress * (1f - progress);
        }
    }
}
