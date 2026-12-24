using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 브라운관처럼 가운데 한 줄에서 켜지고, 한 줄로 접히며 꺼진다.
    public sealed class CrtScreenView : MonoBehaviour
    {
        [SerializeField] private RawImage _screen;
        [SerializeField, Min(0.05f)] private float _turnOnSeconds = 0.35f;
        [SerializeField, Min(0.05f)] private float _turnOffSeconds = 0.3f;

        private GraphicShaderValue _power;

        public float TurnOffSeconds
        {
            get { return _turnOffSeconds; }
        }

        private void Awake()
        {
            _power = new GraphicShaderValue(_screen, "_Power");
            _power.Set(0f);
        }

        private void OnDestroy()
        {
            _power.Dispose();
        }

        public void TurnOn()
        {
            AnimatePower(0f, 1f, _turnOnSeconds);
        }

        public void TurnOff()
        {
            AnimatePower(1f, 0f, _turnOffSeconds);
        }

        private void AnimatePower(float from, float to, float seconds)
        {
            _power.Animate(from, to, seconds).SetEase(Ease.InOutSine).SetUpdate(true).SetLink(gameObject);
        }
    }
}
