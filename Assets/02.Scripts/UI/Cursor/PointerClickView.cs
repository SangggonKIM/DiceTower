using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 누르는 동안 스페이드가 새하얘지고, 가리키는 한 점에서 불꽃이 터진다.
    public sealed class PointerClickView : MonoBehaviour
    {
        [SerializeField] private CursorSkinView _skin;
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _restSprite;
        [SerializeField] private Sprite _pressedSprite;
        [SerializeField] private OneShotFlipbookView _clickSpark;

        private Tween _sparking;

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
            _sparking?.Kill();
            _clickSpark.Hide();
        }

        private void ShowPressed()
        {
            _image.sprite = _pressedSprite;
            _sparking?.Kill();
            _sparking = _clickSpark.CreatePlayTween().SetUpdate(true);
        }

        private void ShowReleased()
        {
            _image.sprite = _restSprite;
        }
    }
}
