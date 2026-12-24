using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 마일스톤 보물 상자. 벨트 위에서 닫힌 채 기다리다가, 열리면 금화가 반짝이고 클로버가 빛난다.
    public sealed class MilestoneChestView : MonoBehaviour
    {
        private const float IdleRockSeconds = 2.2f;
        private const float IdleRockDegrees = 3f;
        private const float IdleRestSeconds = 1.6f;
        private const int IdleRockVibrato = 8;

        [SerializeField] private RectTransform _root;
        [Tooltip("바닥을 축으로 눌리고 기울도록 피벗을 아래 가운데로 둔다.")]
        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _closedSprite;
        [Tooltip("닫힌 그림 다음부터 활짝 열린 그림까지.")]
        [SerializeField] private Sprite[] _openingSprites;
        [Tooltip("열려 있는 동안 금화가 흔들리고 반짝이는 그림을 돌린다.")]
        [SerializeField] private ImageLoopView _goldLoop;
        [Tooltip("열려 있을 때만 켜는 빛살, 후광, 클로버의 부모.")]
        [SerializeField] private CanvasGroup[] _openLights;
        [Tooltip("힘을 받는 동안 상자 뒤에서 새어 나오는 빛.")]
        [SerializeField] private Image _chargeGlow;
        [SerializeField, Min(0.01f)] private float _openFrameSeconds = 0.05f;

        private Tween _idleRocking;

        public Transform ChargeTarget
        {
            get { return _chargeGlow.transform; }
        }

        public void ShowClosed(float horizontalPosition)
        {
            Rest(horizontalPosition);
            _goldLoop.enabled = false;
            SetOpenLightsActive(false);
            _image.sprite = _closedSprite;
            _idleRocking = DOTween.Sequence()
                .SetUpdate(true)
                .AppendInterval(IdleRestSeconds)
                .Append(_body.DOPunchRotation(new Vector3(0f, 0f, IdleRockDegrees), IdleRockSeconds * 0.4f, IdleRockVibrato, 0.5f))
                .SetLoops(-1);
        }

        public void ShowOpen(float horizontalPosition)
        {
            Rest(horizontalPosition);
            ShowGold();
            ShowOpenLights(1f);
        }

        public void Hide()
        {
            _idleRocking?.Kill();
            _root.gameObject.SetActive(false);
        }

        // 점수판에서 날아온 힘을 받아 덜컹거리며 빛이 새어 나온다.
        public Sequence CreateCharge(float seconds)
        {
            return DOTween.Sequence()
                .AppendCallback(StopIdle)
                .Append(_body.DOPunchRotation(new Vector3(0f, 0f, 14f), seconds, 14, 0.8f))
                .Join(_body.DOPunchScale(new Vector3(0.16f, 0.2f, 0f), seconds, 8, 0.6f))
                .Join(ValueTween.Create(0f, 1f, seconds, ShowChargeGlow));
        }

        // 벨트가 출발하면 뒤로 기울었다가, 멈추면 앞으로 쏠린다.
        public Sequence CreateRide(float toHorizontalPosition, float seconds)
        {
            return DOTween.Sequence()
                .AppendCallback(StopIdle)
                .Append(_root.DOAnchorPosX(toHorizontalPosition, seconds).SetEase(Ease.InOutCubic))
                .Join(_body.DOLocalRotate(new Vector3(0f, 0f, -7f), seconds * 0.35f).SetEase(Ease.OutQuad))
                .Insert(seconds * 0.6f, _body.DOLocalRotate(new Vector3(0f, 0f, 8f), seconds * 0.4f).SetEase(Ease.InOutQuad))
                .Append(_body.DOLocalRotate(Vector3.zero, 0.35f).SetEase(Ease.OutElastic));
        }

        public Sequence CreateOpen()
        {
            Sequence opening = DOTween.Sequence()
                .Append(_body.DOScale(new Vector3(1.14f, 0.8f, 1f), 0.09f).SetEase(Ease.OutQuad));
            foreach (Sprite openingSprite in _openingSprites)
            {
                Sprite shownSprite = openingSprite;
                opening.AppendCallback(() => _image.sprite = shownSprite).AppendInterval(_openFrameSeconds);
            }

            float openedTime = opening.Duration();
            opening.Insert(0.09f, _body.DOScale(new Vector3(0.9f, 1.25f, 1f), 0.1f).SetEase(Ease.OutQuad));
            opening.Insert(0.19f, _body.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutElastic));
            opening.InsertCallback(openedTime, ShowGold);
            opening.Insert(openedTime, ValueTween.Create(0f, 1f, 0.25f, ShowOpenLights));
            opening.Insert(openedTime, ValueTween.Create(1f, 0f, 0.5f, ShowChargeGlow));
            return opening;
        }

        private void OnDisable()
        {
            _idleRocking?.Kill();
        }

        private void ShowGold()
        {
            SetOpenLightsActive(true);
            _goldLoop.enabled = true;
        }

        private void SetOpenLightsActive(bool isActive)
        {
            foreach (CanvasGroup openLight in _openLights)
            {
                openLight.gameObject.SetActive(isActive);
            }
        }

        private void ShowOpenLights(float alpha)
        {
            foreach (CanvasGroup openLight in _openLights)
            {
                openLight.alpha = alpha;
            }
        }

        private void Rest(float horizontalPosition)
        {
            StopIdle();
            _root.gameObject.SetActive(true);
            _root.anchoredPosition = new Vector2(horizontalPosition, _root.anchoredPosition.y);
            ShowChargeGlow(0f);
        }

        private void StopIdle()
        {
            _idleRocking?.Kill();
            _body.localRotation = Quaternion.identity;
            _body.localScale = Vector3.one;
        }

        private void ShowChargeGlow(float alpha)
        {
            _chargeGlow.enabled = alpha > 0f;
            Color color = _chargeGlow.color;
            color.a = alpha;
            _chargeGlow.color = color;
        }
    }
}
