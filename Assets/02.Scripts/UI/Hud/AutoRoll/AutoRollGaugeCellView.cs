using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 게이지 한 칸. 왼쪽부터 차오르고, 다 차는 순간 밝은 색으로 바뀌며 튄다.
    public sealed class AutoRollGaugeCellView : MonoBehaviour
    {
        private const float RestScale = 1f;

        [SerializeField] private Image _fill;
        [SerializeField] private Graphic _flash;
        [SerializeField] private Sprite _fillingSprite;
        [SerializeField] private Sprite _filledSprite;
        [Tooltip("도트가 흐려지지 않게 이 크기 단위로만 늘어난다(기준 해상도 px).")]
        [SerializeField, Min(1f)] private float _pixelSize = 2f;
        [SerializeField, Min(1f)] private float _popPeakScale = 1.45f;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.35f;
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.22f;

        private float _fullWidth;
        private bool _isFilled;
        private Sequence _popping;

        public void ShowFill(float ratio)
        {
            float width = Mathf.Floor(_fullWidth * Mathf.Clamp01(ratio) / _pixelSize) * _pixelSize;
            if (!Mathf.Approximately(_fill.rectTransform.sizeDelta.x, width))
            {
                _fill.rectTransform.sizeDelta = new Vector2(width, _fill.rectTransform.sizeDelta.y);
                _fill.enabled = width > 0f;
            }

            bool isFilled = ratio >= 1f;
            if (_isFilled == isFilled)
            {
                return;
            }

            _isFilled = isFilled;
            _fill.sprite = isFilled ? _filledSprite : _fillingSprite;
            if (isFilled)
            {
                Pop(0f);
            }
        }

        public void Pop(float delaySeconds)
        {
            _popping?.Kill();
            transform.localScale = Vector3.one * RestScale;
            _popping = DOTween.Sequence().SetUpdate(true)
                .AppendInterval(delaySeconds)
                .AppendCallback(() => ShowFlash(1f))
                .Append(ScalePulse.PlayBounce(transform, RestScale, _popPeakScale, _popSeconds))
                .Insert(delaySeconds, ValueTween.Create(1f, 0f, _flashSeconds, ShowFlash));
        }

        private void Awake()
        {
            _fullWidth = _fill.rectTransform.sizeDelta.x;
            ShowFill(0f);
            ShowFlash(0f);
        }

        private void OnDisable()
        {
            _popping?.Kill();
            transform.localScale = Vector3.one * RestScale;
            ShowFlash(0f);
        }

        private void ShowFlash(float alpha)
        {
            Color color = _flash.color;
            color.a = alpha;
            _flash.color = color;
        }
    }
}
