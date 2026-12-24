using UnityEngine;

namespace Game.Ingame
{
    // 흔드는 동안 통 테두리가 빛난다. 충전 게이지가 찰수록 시안에서 금색으로 진해지고 빠르게 깜빡인다.
    public sealed class TubChargeGlowView : MonoBehaviour
    {
        private const float FullTurn = Mathf.PI * 2f;

        [SerializeField] private SpriteRenderer _glow;
        [SerializeField] private Color _weakColor = new Color(0f, 0.94f, 1f, 0.2f);
        [SerializeField] private Color _strongColor = new Color(1f, 0.86f, 0.2f, 0.95f);
        [SerializeField, Range(0f, 1f)] private float _quickStrength = 0.3f;
        [SerializeField] private float _weakBlinksPerSecond = 2f;
        [SerializeField] private float _strongBlinksPerSecond = 9f;
        [SerializeField, Range(0f, 1f)] private float _blinkDepth = 0.35f;
        [SerializeField] private float _fadeSeconds = 0.35f;

        private IChargeRollInput _chargeRollInput;
        private float _maxGaugeValue;
        private float _blinkPhase;

        public void Construct(IChargeRollInput chargeRollInput, float maxGaugeValue)
        {
            _chargeRollInput = chargeRollInput;
            _maxGaugeValue = maxGaugeValue;
        }

        private void Awake()
        {
            _glow.enabled = false;
        }

        private void Update()
        {
            if (_chargeRollInput == null)
            {
                return;
            }

            switch (_chargeRollInput.Phase)
            {
                case RollPhase.Charging:
                    ShineAt(Mathf.Clamp01((float)_chargeRollInput.ChargeGaugeValue / _maxGaugeValue));
                    break;
                case RollPhase.Shaking:
                    ShineAt(_quickStrength);
                    break;
                default:
                    FadeOut();
                    break;
            }
        }

        private void ShineAt(float strength)
        {
            _blinkPhase += Mathf.Lerp(_weakBlinksPerSecond, _strongBlinksPerSecond, strength) * Time.unscaledDeltaTime * FullTurn;
            Color color = Color.Lerp(_weakColor, _strongColor, strength);
            color.a *= 1f - (_blinkDepth * (0.5f + (0.5f * Mathf.Sin(_blinkPhase))));
            _glow.color = color;
            _glow.enabled = true;
        }

        private void FadeOut()
        {
            if (!_glow.enabled)
            {
                return;
            }

            Color color = _glow.color;
            color.a = Mathf.MoveTowards(color.a, 0f, Time.unscaledDeltaTime / _fadeSeconds);
            _glow.color = color;
            _glow.enabled = color.a > 0f;
        }
    }
}
