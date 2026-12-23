using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 프로토타입 banner 애니메이션: 3배에서 줄어들며 나타나 살짝 튀고, 머문 뒤 위로 사라진다(약 1.5초).
    public sealed class ScreenBannerView : MonoBehaviour, IScreenBanner
    {
        private const float StartScale = 3f;
        private const float AppearSeconds = 0.18f;
        private const float BounceScale = 1.1f;
        private const float BounceSeconds = 0.12f;
        private const float HoldSeconds = 0.9f;
        private const float FadeSeconds = 0.3f;
        private const float RiseDistance = 36f;

        [SerializeField] private TMP_Text _bannerText;

        private Vector2 _restPosition;
        private Sequence _bannerSequence;

        public void ShowBanner(string text, Color color)
        {
            _bannerSequence?.Kill();
            RectTransform bannerTransform = _bannerText.rectTransform;
            bannerTransform.anchoredPosition = _restPosition;
            bannerTransform.localScale = Vector3.one * StartScale;
            _bannerText.text = text;
            _bannerText.color = color;
            _bannerText.alpha = 0f;
            _bannerText.gameObject.SetActive(true);

            _bannerSequence = DOTween.Sequence()
                .Append(bannerTransform.DOScale(1f, AppearSeconds).SetEase(Ease.OutQuad))
                .Join(DOTween.To(() => _bannerText.alpha, alpha => _bannerText.alpha = alpha, 1f, AppearSeconds))
                .Append(bannerTransform.DOScale(BounceScale, BounceSeconds * 0.5f))
                .Append(bannerTransform.DOScale(1f, BounceSeconds * 0.5f))
                .AppendInterval(HoldSeconds)
                .Append(DOTween.To(() => _bannerText.alpha, alpha => _bannerText.alpha = alpha, 0f, FadeSeconds))
                .Join(bannerTransform.DOAnchorPosY(_restPosition.y + RiseDistance, FadeSeconds))
                .OnComplete(() => _bannerText.gameObject.SetActive(false));
        }

        private void Awake()
        {
            _restPosition = _bannerText.rectTransform.anchoredPosition;
            _bannerText.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _bannerSequence?.Kill();
        }
    }
}
