using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 전구 하나: 꺼짐, 켜짐, 불빛이 지나갈 때의 눈부심.
    public sealed class JackpotBulb : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _offSprite;
        [SerializeField] private Sprite _litSprite;
        [SerializeField] private Sprite _glaringSprite;
        [SerializeField, Min(1f)] private float _popScale = 2.2f;
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.35f;

        private Sequence _popping;

        public void Place(bool isShown, float x)
        {
            gameObject.SetActive(isShown);
            _image.rectTransform.anchoredPosition = new Vector2(x, 0f);
        }

        public void SetLit(bool isLit)
        {
            _popping?.Kill();
            transform.localScale = Vector3.one;
            _image.sprite = isLit ? _litSprite : _offSprite;
        }

        public void SetGlaring(bool isGlaring)
        {
            _image.sprite = isGlaring ? _glaringSprite : _litSprite;
        }

        public void PopOn()
        {
            SetLit(true);
            _image.sprite = _glaringSprite;
            _popping = ScalePulse.PlayBounce(transform, 1f, _popScale, _popSeconds)
                .AppendCallback(() => SetGlaring(false))
                .SetUpdate(true);
        }

        private void OnDisable()
        {
            _popping?.Kill();
        }
    }
}
