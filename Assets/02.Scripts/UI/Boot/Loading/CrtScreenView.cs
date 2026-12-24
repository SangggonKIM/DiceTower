using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 브라운관처럼 가운데 한 점에서 가로줄로 켜지고, 한 줄로 접히며 꺼진다. 켜고 끄는 소리의 타격은 움직임이 시작하는 순간에 맞춘다.
    public sealed class CrtScreenView : MonoBehaviour
    {
        [SerializeField] private RawImage _screen;
        [SerializeField, Min(0.05f)] private float _turnOnSeconds = 0.35f;
        [SerializeField, Min(0.05f)] private float _turnOffSeconds = 0.3f;

        [SerializeField] private SfxData _turnOnSfx;
        [SerializeField] private SfxData _turnOffSfx;

        private GraphicShaderValue _power;
        private ISfxPlayer _sfxPlayer;

        public float TurnOnSeconds
        {
            get { return _turnOnSeconds; }
        }

        public float TurnOffSeconds
        {
            get { return _turnOffSeconds; }
        }

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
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
            _sfxPlayer.PlaySfxFromHit(_turnOnSfx);
            AnimatePower(0f, 1f, _turnOnSeconds);
        }

        public void TurnOff()
        {
            _sfxPlayer.PlaySfxFromHit(_turnOffSfx);
            AnimatePower(1f, 0f, _turnOffSeconds);
        }

        private void AnimatePower(float from, float to, float seconds)
        {
            _power.Animate(from, to, seconds).SetEase(Ease.InOutSine).SetUpdate(true).SetLink(gameObject);
        }
    }
}
