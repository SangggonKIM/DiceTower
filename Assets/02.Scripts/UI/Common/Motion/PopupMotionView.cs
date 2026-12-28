using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 창 하나의 등장과 퇴장: 위에서 기울어진 채 떨어져 튕기며 멈추고, 안의 부품이 차례로 튀어나온다. 닫힐 때는 빠르게 쪼그라든다.
    // 배속·일시정지와 무관한 실제 시간이다.
    public sealed class PopupMotionView : MonoBehaviour
    {
        private const float ExitScale = 0.85f;

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _panel;
        [Tooltip("창이 자리 잡는 동안 이 차례대로 튀어나온다.")]
        [SerializeField] private RectTransform[] _parts = Array.Empty<RectTransform>();
        [SerializeField, Min(0.01f)] private float _enterSeconds = 0.42f;
        [SerializeField, Range(0.1f, 1f)] private float _startScale = 0.7f;
        [SerializeField, Range(-30f, 30f)] private float _startDegrees = -5f;
        [SerializeField] private float _dropHeight = 90f;
        [SerializeField, Min(0f)] private float _firstPartDelay = 0.12f;
        [SerializeField, Min(0f)] private float _partInterval = 0.05f;
        [SerializeField, Min(0.01f)] private float _partSeconds = 0.32f;
        [SerializeField, Min(0.01f)] private float _exitSeconds = 0.13f;
        [SerializeField] private SfxData _enterSfx;
        [Tooltip("들어오기 시작해 창이 처음 제자리에 닿는 때. 소리의 타격이 여기에 온다.")]
        [SerializeField, Min(0f)] private float _landSeconds = 0.18f;
        [SerializeField] private SfxData _exitSfx;

        private ISfxPlayer _sfxPlayer;
        private Vector2 _restPosition;
        private Sequence _moving;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void PlayEnter()
        {
            _moving?.Kill();
            _group.alpha = 0f;
            _group.blocksRaycasts = true;
            _panel.localScale = Vector3.one * _startScale;
            _panel.localRotation = Quaternion.Euler(0f, 0f, _startDegrees);
            _panel.anchoredPosition = _restPosition + (Vector2.up * _dropHeight);
            _moving = DOTween.Sequence()
                .SetUpdate(true)
                .Join(_group.DOFade(1f, _enterSeconds * 0.35f))
                .Join(_panel.DOScale(1f, _enterSeconds).SetEase(Ease.OutBack))
                .Join(_panel.DOLocalRotate(Vector3.zero, _enterSeconds).SetEase(Ease.OutBack))
                .Join(_panel.DOAnchorPos(_restPosition, _enterSeconds).SetEase(Ease.OutBack))
                .InsertSfx(_landSeconds, _sfxPlayer, _enterSfx);
            for (int partOrder = 0; partOrder < _parts.Length; partOrder++)
            {
                RectTransform part = _parts[partOrder];
                part.localScale = Vector3.zero;
                _moving.Insert(_firstPartDelay + (partOrder * _partInterval), part.DOScale(1f, _partSeconds).SetEase(Ease.OutBack));
            }
        }

        public void PlayExit(Action onHidden)
        {
            _moving?.Kill();
            _group.blocksRaycasts = false;
            _sfxPlayer.PlaySfxFromHit(_exitSfx);
            _moving = DOTween.Sequence()
                .SetUpdate(true)
                .Join(_group.DOFade(0f, _exitSeconds))
                .Join(_panel.DOScale(ExitScale, _exitSeconds).SetEase(Ease.InBack))
                .OnComplete(() => onHidden());
        }

        private void Awake()
        {
            _restPosition = _panel.anchoredPosition;
        }

        private void OnDisable()
        {
            _moving?.Kill();
            _group.alpha = 1f;
            _group.blocksRaycasts = true;
            _panel.localScale = Vector3.one;
            _panel.localRotation = Quaternion.identity;
            _panel.anchoredPosition = _restPosition;
            foreach (RectTransform part in _parts)
            {
                part.localScale = Vector3.one;
            }
        }
    }
}
