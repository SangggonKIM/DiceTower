using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 전구 달린 간판 하나(TOTAL GOLD, THIS ROLL). 골드가 움직일 때 간판 전체가 튕기고 전구가 한꺼번에 켜진다.
    public sealed class MarqueeSignView : MonoBehaviour
    {
        private const int TiltVibrato = 7;
        private const float TiltElasticity = 0.7f;
        private const float DipDownRatio = 0.2f;

        private static readonly int HaloStrengthId = Shader.PropertyToID("_HaloStrength");

        [SerializeField] private RectTransform _sign;
        [Tooltip("전구가 모두 켜진 그림.")]
        [SerializeField] private Image _lamps;

        [Header("튀기 (약하게 x → 세게 y)")]
        [SerializeField] private Vector2 _popScale = new Vector2(1.025f, 1.13f);
        [SerializeField] private Vector2 _popDegrees = new Vector2(0.6f, 3.5f);
        [SerializeField] private Vector2 _lampAlpha = new Vector2(0.45f, 1f);
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.5f;
        [SerializeField, Min(0.05f)] private float _lampFadeSeconds = 0.55f;

        [Header("눌리기 (골드를 쓸 때, 새 굴림)")]
        [SerializeField] private Vector2 _dipScale = new Vector2(1.03f, 0.92f);
        [SerializeField, Min(0.05f)] private float _dipSeconds = 0.4f;

        [Header("글자 글로우")]
        [SerializeField] private TMP_Text[] _glowingTexts;
        [SerializeField] private Vector2 _haloStrength = new Vector2(0.35f, 0.9f);
        [SerializeField, Min(0.1f)] private float _haloBreathSeconds = 2.2f;

        private Material _glowMaterial;
        private Tween _scaleTween;
        private Tween _tiltTween;
        private Tween _lampTween;
        private float _tiltDirection = 1f;

        public void Pop(float strength)
        {
            _scaleTween?.Kill();
            _scaleTween = ScalePulse.PlayBounce(_sign, 1f, PickByStrength(_popScale, strength), _popSeconds);

            // 같은 쪽으로만 기울면 기계처럼 보여서 번갈아 기울인다.
            _tiltDirection = -_tiltDirection;
            _tiltTween?.Kill();
            _sign.localRotation = Quaternion.identity;
            var tilt = new Vector3(0f, 0f, PickByStrength(_popDegrees, strength) * _tiltDirection);
            _tiltTween = _sign.DOPunchRotation(tilt, _popSeconds, TiltVibrato, TiltElasticity);

            LightLamps(PickByStrength(_lampAlpha, strength));
        }

        public void Dip()
        {
            _scaleTween?.Kill();
            _scaleTween = DOTween.Sequence()
                .Append(_sign.DOScale(new Vector3(_dipScale.x, _dipScale.y, 1f), _dipSeconds * DipDownRatio).SetEase(Ease.OutQuad))
                .Append(_sign.DOScale(1f, _dipSeconds * (1f - DipDownRatio)).SetEase(Ease.OutBack));
        }

        private static float PickByStrength(Vector2 weakToStrong, float strength)
        {
            return Mathf.Lerp(weakToStrong.x, weakToStrong.y, strength);
        }

        private void LightLamps(float alpha)
        {
            _lampTween?.Kill();
            ShowLamps(alpha);
            _lampTween = _lamps.DOFade(0f, _lampFadeSeconds).SetEase(Ease.InQuad);
        }

        private void ShowLamps(float alpha)
        {
            Color color = _lamps.color;
            color.a = alpha;
            _lamps.color = color;
        }

        // 공용 재질을 바꾸면 에셋이 고쳐지므로 간판마다 복사본 하나를 나눠 쓴다.
        private void Awake()
        {
            _glowMaterial = new Material(_glowingTexts[0].fontSharedMaterial);
            foreach (TMP_Text text in _glowingTexts)
            {
                text.fontSharedMaterial = _glowMaterial;
            }

            ShowLamps(0f);
        }

        private void Update()
        {
            float breath = 0.5f + (0.5f * Mathf.Sin(Time.unscaledTime / _haloBreathSeconds * Mathf.PI * 2f));
            _glowMaterial.SetFloat(HaloStrengthId, PickByStrength(_haloStrength, breath));
        }

        private void OnDisable()
        {
            _scaleTween?.Kill();
            _tiltTween?.Kill();
            _lampTween?.Kill();
            _sign.localScale = Vector3.one;
            _sign.localRotation = Quaternion.identity;
            ShowLamps(0f);
        }

        private void OnDestroy()
        {
            Destroy(_glowMaterial); // allow-instantiate: 직접 복사한 재질이라 직접 지운다
        }
    }
}
