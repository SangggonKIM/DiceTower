using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 고른 카드 옆으로 튀어나오는 "받기" 버튼. 버튼 자신의 눌림은 공통 버튼 움직임이 맡고, 여기서는 부모만 움직인다.
    public sealed class AugmentClaimButtonView : MonoBehaviour
    {
        [SerializeField] private AugmentCardFeelData _feel;
        [SerializeField] private RectTransform _root;
        [SerializeField] private Button _button;
        [Tooltip("카드 오른쪽 가장자리에서 버튼 왼쪽 가장자리까지.")]
        [SerializeField] private float _gap = 14f;

        private Sequence _popping;

        public event Action OnPressed;

        public void SetPressable(bool isPressable)
        {
            _button.interactable = isPressable;
        }

        public void PopOutBeside(RectTransform card)
        {
            _popping?.Kill();
            Vector3 cardEdge = card.TransformPoint(new Vector3(card.rect.xMax, card.rect.center.y));
            Vector2 hidden = (Vector2)_root.parent.InverseTransformPoint(cardEdge) + new Vector2(0f, _feel.SelectLift);
            _root.gameObject.SetActive(true);
            _root.localPosition = hidden;
            _root.localScale = Vector3.zero;
            _popping = DOTween.Sequence()
                .SetUpdate(true)
                .Join(_root.DOLocalMoveX(hidden.x + _gap, _feel.ClaimButtonPopSeconds).SetEase(Ease.OutBack))
                .Join(_root.DOScale(1f, _feel.ClaimButtonPopSeconds).SetEase(Ease.OutBack));
        }

        public void Hide()
        {
            _popping?.Kill();
            _root.gameObject.SetActive(false);
        }

        private void Awake()
        {
            _button.onClick.AddListener(Press);
        }

        private void OnDestroy()
        {
            _popping?.Kill();
            _button.onClick.RemoveListener(Press);
        }

        private void Press()
        {
            OnPressed?.Invoke();
        }
    }
}
