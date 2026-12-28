using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 한 번도 가진 적 없는 증강 카드의 모서리에 붙는 NEW! 딱지. 카드가 기울면 모서리를 따라간다.
    public sealed class CardNewBadgeView : MonoBehaviour
    {
        [SerializeField] private Image _badge;
        [SerializeField] private Image _face;
        [SerializeField] private CardTiltMesh _faceTilt;
        [Tooltip("카드 가운데에서 딱지까지. 카드 가장자리가 0.5.")]
        [SerializeField] private Vector2 _cornerFromCenter = new Vector2(0.4f, 0.48f);
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.3f;

        private Tween _popping;

        public void Show()
        {
            _popping?.Kill();
            _badge.gameObject.SetActive(true);
            _badge.rectTransform.localScale = Vector3.zero;
            _popping = _badge.rectTransform.DOScale(1f, _popSeconds).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void Hide()
        {
            _popping?.Kill();
            _badge.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            _badge.rectTransform.anchoredPosition = _faceTilt.PointOnCard(_cornerFromCenter);
            _badge.color = _face.color;
        }

        private void OnDisable()
        {
            _popping?.Kill();
        }
    }
}
