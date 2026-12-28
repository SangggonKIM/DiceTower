using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 카드 앞면의 빛: 스치는 빛줄기, 고른 카드의 금색 테두리, 받을 때의 번쩍임.
    // 값마다 머티리얼을 복사하면 마지막 하나만 화면에 남아서, 카드마다 복사본 하나를 여기서만 들고 바꾼다.
    public sealed class CardFaceLight : MonoBehaviour
    {
        private const float ShineStart = 0f;
        private const float ShineEnd = 1f;
        private const float FlashPeakRatio = 0.35f;
        private static readonly int ShineId = Shader.PropertyToID("_Shine");
        private static readonly int RimId = Shader.PropertyToID("_Rim");
        private static readonly int FlashId = Shader.PropertyToID("_Flash");

        [SerializeField] private Image _face;

        private Material _material;
        private Tween _shining;

        public void SweepShine(float seconds)
        {
            _shining?.Kill();
            _shining = ValueTween.Create(ShineStart, ShineEnd, seconds, SetShine).SetUpdate(true);
        }

        public void SetRim(float amount)
        {
            OwnMaterial().SetFloat(RimId, amount);
        }

        public Tween CreateFlash(float seconds)
        {
            return DOTween.Sequence()
                .Append(ValueTween.Create(0f, 1f, seconds * FlashPeakRatio, SetFlash))
                .Append(ValueTween.Create(1f, 0f, seconds * (1f - FlashPeakRatio), SetFlash));
        }

        public void TurnOff()
        {
            _shining?.Kill();
            SetShine(ShineStart);
            SetRim(0f);
            SetFlash(0f);
        }

        // 켜지는 순서에 따라 Awake보다 먼저 불릴 수 있어서 처음 쓸 때 만든다.
        private Material OwnMaterial()
        {
            if (_material == null)
            {
                _material = new Material(_face.material);
                _face.material = _material;
            }

            return _material;
        }

        private void SetShine(float amount)
        {
            OwnMaterial().SetFloat(ShineId, amount);
        }

        private void SetFlash(float amount)
        {
            OwnMaterial().SetFloat(FlashId, amount);
        }

        private void OnDisable()
        {
            _shining?.Kill();
        }

        private void OnDestroy()
        {
            Destroy(_material); // allow-instantiate: 카드마다 하나 복사한 머티리얼
        }
    }
}
