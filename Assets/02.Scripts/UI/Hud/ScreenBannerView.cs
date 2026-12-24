using DG.Tweening;
using Game.Common;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 프로토타입 banner 애니메이션: 3배에서 줄어들며 나타나 글자마다 튀며 출렁이고, 머문 뒤 위로 사라진다(약 1.5초).
    public sealed class ScreenBannerView : MonoBehaviour, IScreenBanner
    {
        private const float StartScale = 3f;
        private const float AppearSeconds = 0.18f;
        private const float BounceScale = 1.25f;
        private const float BounceSeconds = 0.5f;
        private const float HoldSeconds = 0.5f;
        private const float TiltDegrees = 5f;
        private const int TiltVibrato = 8;
        private const float TiltElasticity = 0.8f;
        private const float VanishScale = 0.7f;
        private const float FadeSeconds = 0.3f;
        private const float RiseDistance = 36f;

        [SerializeField] private TMP_Text _bannerText;
        [SerializeField] private JigglingText _characters;

        private Vector2 _restPosition;
        private Sequence _bannerSequence;

        public void ShowBanner(string text, Color color)
        {
            _bannerSequence?.Kill();
            RectTransform bannerTransform = _bannerText.rectTransform;
            bannerTransform.anchoredPosition = _restPosition;
            bannerTransform.localScale = Vector3.one * StartScale;
            bannerTransform.localRotation = Quaternion.identity;
            _bannerText.text = text;
            _bannerText.color = color;
            _bannerText.alpha = 0f;
            _bannerText.gameObject.SetActive(true);

            _bannerSequence = DOTween.Sequence()
                .Append(bannerTransform.DOScale(1f, AppearSeconds).SetEase(Ease.OutQuad))
                .Join(DOTween.To(() => _bannerText.alpha, alpha => _bannerText.alpha = alpha, 1f, AppearSeconds))
                .AppendCallback(() => _characters.Jiggle(1f))
                .Append(ScalePulse.PlayBounce(bannerTransform, 1f, BounceScale, BounceSeconds))
                .Join(bannerTransform.DOPunchRotation(new Vector3(0f, 0f, TiltDegrees), BounceSeconds, TiltVibrato, TiltElasticity))
                .AppendInterval(HoldSeconds)
                .Append(DOTween.To(() => _bannerText.alpha, alpha => _bannerText.alpha = alpha, 0f, FadeSeconds))
                .Join(bannerTransform.DOAnchorPosY(_restPosition.y + RiseDistance, FadeSeconds))
                .Join(bannerTransform.DOScale(VanishScale, FadeSeconds).SetEase(Ease.InBack))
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
