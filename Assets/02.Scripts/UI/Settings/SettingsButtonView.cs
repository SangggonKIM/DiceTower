using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    // 톱니 그림의 평소·올림·눌림은 Button의 Sprite Swap이 바꾸고, 여기서는 말풍선과 설정 창을 여닫을 때의 튕김만 맡는다.
    public sealed class SettingsButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float RestScale = 1f;

        [SerializeField] private PopupToggle _settingsPopup;
        [SerializeField] private RectTransform _icon;
        [SerializeField] private GameObject _tooltip;
        [SerializeField, Min(1f)] private float _bouncePeakScale = 1.12f;
        [SerializeField, Min(0.01f)] private float _bounceSeconds = 0.24f;

        private Sequence _bouncing;

        public void OnPointerEnter(PointerEventData eventData)
        {
            _tooltip.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _tooltip.SetActive(false);
        }

        private void OnEnable()
        {
            _settingsPopup.OnOpened += HideTooltipAndBounce;
            _settingsPopup.OnClosed += Bounce;
            ReturnToRest();
        }

        private void OnDisable()
        {
            _settingsPopup.OnOpened -= HideTooltipAndBounce;
            _settingsPopup.OnClosed -= Bounce;
            ReturnToRest();
        }

        // ESC로 열면 마우스가 버튼 위에 그대로 있어서 떠났다는 알림이 바로 오지 않는다.
        private void HideTooltipAndBounce()
        {
            _tooltip.SetActive(false);
            Bounce();
        }

        private void Bounce()
        {
            _bouncing?.Kill();
            _bouncing = ScalePulse.Play(_icon, RestScale, _bouncePeakScale, _bounceSeconds).SetUpdate(true);
        }

        private void ReturnToRest()
        {
            _bouncing?.Kill();
            _icon.localScale = Vector3.one * RestScale;
            _tooltip.SetActive(false);
        }
    }
}
