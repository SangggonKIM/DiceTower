using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 카드 선택·확정처럼 결정을 내리는 버튼에 붙인다. 누르면 살짝 커졌다 돌아오고, 클릭음 대신 확인음이 난다(ButtonSfxPresenter).
    [RequireComponent(typeof(Button))]
    public sealed class ConfirmButton : MonoBehaviour
    {
        public const float PulseSeconds = 0.12f;
        private const float PeakRatio = 1.08f;
        private const float RestScale = 1f;

        private Button _button;
        private Tween _pulse;

        public event Action OnConfirmed;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(Confirm);
        }

        private void Confirm()
        {
            _pulse?.Kill();
            _pulse = ScalePulse.Play(transform, RestScale, PeakRatio, PulseSeconds).SetUpdate(true);
            OnConfirmed?.Invoke();
        }

        private void OnDisable()
        {
            _pulse?.Kill();
            transform.localScale = Vector3.one * RestScale;
        }

        private void OnDestroy()
        {
            _pulse?.Kill();
            _button.onClick.RemoveListener(Confirm);
        }
    }
}
