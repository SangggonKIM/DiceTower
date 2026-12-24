using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 누르는 동안 스페이드가 금빛으로 바뀌고, 누른 자리에서 빛이 네 갈래로 튄다.
    public sealed class PointerClickView : MonoBehaviour
    {
        [SerializeField] private CursorSkinView _skin;
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _restSprite;
        [SerializeField] private Sprite _pressedSprite;
        [SerializeField] private OneShotFlipbookView _clickRays;

        private Tween _raying;

        private void OnEnable()
        {
            _skin.OnPressed += ShowPressed;
            _skin.OnReleased += ShowReleased;
            _image.sprite = _restSprite;
        }

        private void OnDisable()
        {
            _skin.OnPressed -= ShowPressed;
            _skin.OnReleased -= ShowReleased;
            _raying?.Kill();
            _clickRays.Hide();
        }

        private void ShowPressed()
        {
            _image.sprite = _pressedSprite;
            _raying?.Kill();
            _raying = _clickRays.CreatePlayTween().SetUpdate(true);
        }

        private void ShowReleased()
        {
            _image.sprite = _restSprite;
        }
    }
}
