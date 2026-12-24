using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 릴 하나. 위아래로 이어지는 띠의 UV를 굴려서 돌고, 0번 칸(글자 자리)에서 멈춘다.
    public sealed class SlotReelView : MonoBehaviour
    {
        private const int SlotCount = 8;
        private const float ApproachSlots = 2.3f;
        private const float StopOvershoot = 2.2f;

        [SerializeField] private RawImage _strip;
        [SerializeField] private Texture _sharpStrip;
        [SerializeField] private Texture _blurredStrip;
        [SerializeField] private RawImage _letterGlow;
        [SerializeField] private RawImage _letter;
        [SerializeField] private RawImage _letterShine;
        [Tooltip("릴마다 조금씩 다르게 해서 나란히 돌지 않게 한다.")]
        [SerializeField, Min(0.1f)] private float _speedRatio = 1f;

        private Rect _stripRest;
        private Rect _letterRest;
        private float _wordShift;
        private float _position;
        private float _slotsPerSecond;
        private float _flash;
        private Color _letterColor = Color.white;
        private float _brightness;
        private bool _isSpinning;
        private Tween _moving;
        private Tween _flashing;

        private void Awake()
        {
            _stripRest = _strip.uvRect;
            _letterRest = _letter.uvRect;
        }

        private void OnDisable()
        {
            _moving?.Kill();
            _flashing?.Kill();
            _flash = 0f;
            ShowSpinning(false);
            MoveTo(0f);
        }

        private void Update()
        {
            if (_isSpinning)
            {
                MoveTo(_position + (_slotsPerSecond * _speedRatio * Time.unscaledDeltaTime));
            }
        }

        public void Spin(float slotsPerSecond)
        {
            _slotsPerSecond = slotsPerSecond;
            if (!_isSpinning)
            {
                _moving?.Kill();
                ShowSpinning(true);
            }
        }

        // 빠르게 도는 중이라 티가 나지 않으므로, 글자 바로 앞 칸으로 옮긴 뒤 굴러 들어온다.
        public void StopOnLetter(float seconds)
        {
            ShowSpinning(false);
            _moving?.Kill();
            _moving = ValueTween.Create(-ApproachSlots, 0f, seconds, MoveTo).SetEase(Ease.OutBack, StopOvershoot).SetUpdate(true);
            Flash(seconds * 2f);
        }

        public void Hop(float slots, float seconds)
        {
            _moving?.Kill();
            _moving = ValueTween.Create(0f, 1f, seconds, progress => MoveTo(-slots * Mathf.Sin(progress * Mathf.PI))).SetUpdate(true);
            Flash(seconds);
        }

        // 글자 띠의 앞 절반은 ROLL, 뒤 절반은 LOAD다.
        public void ShowLoadingWord(bool isLoading)
        {
            _wordShift = isLoading ? 0.5f : 0f;
            MoveTo(_position);
        }

        public void Light(Color letterColor, float brightness, Color paperColor)
        {
            _letterColor = letterColor;
            _brightness = brightness;
            _strip.color = _isSpinning ? Color.white : paperColor;
            DrawLetterLight();
        }

        private void Flash(float seconds)
        {
            _flashing?.Kill();
            _flashing = ValueTween.Create(1f, 0f, seconds, flash =>
            {
                _flash = flash;
                DrawLetterLight();
            }).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        private void DrawLetterLight()
        {
            _letter.color = Color.Lerp(_letterColor, Color.white, _flash);
            _letterGlow.color = WithAlpha(_letterColor, Mathf.Max(_brightness, _flash));
            _letterShine.color = WithAlpha(Color.white, Mathf.Max(_brightness, _flash));
        }

        private void ShowSpinning(bool isSpinning)
        {
            _isSpinning = isSpinning;
            _strip.texture = isSpinning ? _blurredStrip : _sharpStrip;
            _letter.enabled = !isSpinning;
            _letterGlow.enabled = !isSpinning;
            _letterShine.enabled = !isSpinning;
        }

        private void MoveTo(float position)
        {
            _position = Mathf.Repeat(position, SlotCount);
            float cells = _strip.texture.height;
            float scrolled = Mathf.Round(_position / SlotCount * cells) / cells;
            _strip.uvRect = Scroll(_stripRest, 0f, scrolled);
            Rect letterRect = Scroll(_letterRest, _wordShift, scrolled);
            _letter.uvRect = letterRect;
            _letterGlow.uvRect = letterRect;
            _letterShine.uvRect = letterRect;
        }

        private static Rect Scroll(Rect rest, float right, float up)
        {
            return new Rect(rest.x + right, rest.y + up, rest.width, rest.height);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}
