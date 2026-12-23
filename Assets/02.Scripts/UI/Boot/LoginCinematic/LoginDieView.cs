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
        private const float SquashEndProgress = 0.25f;
        private const float StretchRatio = 0.4f;
        private const float FlashPulses = 2f;

        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _bodyImage;
        [SerializeField] private Image _glowImage;
        [SerializeField] private RectTransform _shadow;
        [SerializeField] private Image _shadowImage;
        [Tooltip("777이 되는 주사위에만 연결한다. 몸통과 같은 모양을 하얗게 덮는다.")]
        [SerializeField] private Image _flashImage;
        [SerializeField] private Vector2 _shadowOffset = new Vector2(9f, -24f);
        [SerializeField] private LitDiceSprite[] _pipSprites;
        [SerializeField] private LitDiceSprite[] _tumbleSprites;
        [SerializeField] private LitDiceSprite[] _digitSprites;
        [SerializeField] private LitDiceSprite _luckySevenSprite;
        [SerializeField] private float _tumbleFramesPerSecond = 24f;
        [SerializeField, Range(0f, 0.5f)] private float _stopSquash = 0.24f;
        [Tooltip("번쩍일 때 가장 하얀 정도. 1이면 숫자가 가려진다.")]
        [SerializeField, Range(0f, 1f)] private float _flashStrength = 0.6f;

        private Vector2 _restPosition;
        private int _tumbleOffset;

        private void Awake()
        {
            _restPosition = _body.anchoredPosition;
            _tumbleOffset = Random.Range(0, _tumbleSprites.Length);
            Hide();
        }

        public Tween CreateDropTween(Vector2 startPosition, float dropHeight, float duration)
        {
            LitDiceSprite landedSprite = PickRandomPipSprite();
            return ValueTween.Create(0f, 1f, duration, progress => FollowDrop(startPosition, dropHeight, duration, progress, landedSprite))
                .OnStart(() => SetVisible(true));
        }

        public Tween CreateTumbleTween(float duration)
        {
            return ValueTween.Create(0f, duration, duration, ShowTumble);
        }

        // 멈춘 프레임에 가장 납작하고, 되튀며 길쭉해졌다가 제자리에 앉는다.
        public Tween CreateStopBounceTween(float hopHeight, float duration)
        {
            return ValueTween.Create(0f, 1f, duration, progress => BounceAfterStop(hopHeight, progress));
        }

        public Tween CreateFlashTween(float duration)
        {
            return ValueTween.Create(0f, 1f, duration, progress => ShowFlash(1f - Mathf.Repeat(progress * FlashPulses, 1f)))
                .OnStart(() => _flashImage.enabled = true)
                .OnComplete(() => _flashImage.enabled = false);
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

            if (progress < SecondLanding)
            {
                ShowTumble(progress * duration);
                return;
            }

            Show(landedSprite);
        }

        private void ShowTumble(float elapsedSeconds)
        {
            Show(_tumbleSprites[(_tumbleOffset + (int)(elapsedSeconds * _tumbleFramesPerSecond)) % _tumbleSprites.Length]);
        }

        private void BounceAfterStop(float hopHeight, float progress)
        {
            bool isSquashed = progress < SquashEndProgress;
            float hopProgress = Mathf.Max(0f, (progress - SquashEndProgress) / (1f - SquashEndProgress));
            float squash = isSquashed ? _stopSquash * (1f - (progress / SquashEndProgress)) : -_stopSquash * StretchRatio * Mathf.Sin(hopProgress * Mathf.PI);
            float sinkHeight = -0.5f * Mathf.Max(0f, squash) * _body.rect.height * _body.pivot.y;
            _body.localScale = new Vector3(1f + (squash * 0.7f), 1f - squash, 1f);
            Place(_restPosition, isSquashed ? sinkHeight : hopHeight * Arc(hopProgress));
        }

        private void ShowFlash(float alpha)
        {
            _flashImage.sprite = _bodyImage.sprite;
            Color color = _flashImage.color;
            color.a = alpha * _flashStrength;
            _flashImage.color = color;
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
